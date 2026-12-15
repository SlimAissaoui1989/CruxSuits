using CruxIT.Library.DataToolkit.EntityFramework.Enums;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Interceptors;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Files.Tests.UnitTests.Repositories;

public sealed class UploadedFileRepositoryTests : IDisposable
{
    private readonly RepositoryFixture _fixture = new RepositoryFixture();
    private readonly byte[] _content = [1, 2, 3, 4];

    // Contract check: requires upload content;
    // A pass confirms the repository rejects a file with no content;
    // Failure means a contentless file was accepted or the wrong error was returned.
    [Fact]
    public async Task AddAsync_RequiresContent()
    {
        using var fixture = new RepositoryFixture();
        var entity = RepositoryFixture.CreateEntity(content: null, isPublic: true, isSavedInDatabase: true);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _fixture.Repository.AddAsync(entity));

        Assert.Equal("File content is required.", exception.Message);
    }

    // Contract check: adds a database-backed upload;
    // A pass confirms file metadata is populated and the entity is tracked for insertion;
    // Failure means metadata or entity tracking is incorrect.
    [Fact]
    public async Task AddAsync_WhenDatabaseStorageIsSelected_SetsMetadataAndTracksEntity()
    {
        var entity = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);

        var result = await _fixture.Repository.AddAsync(entity);

        Assert.Same(entity, result);
        Assert.NotEqual(Guid.Empty, entity.Id);
        Assert.Equal("image/jpeg", entity.FileType);
        Assert.Equal(".jpg", entity.Extension);
        Assert.Equal(_content.LongLength, entity.SizeInBytes);
        Assert.Equal(_content, entity.Content);
        Assert.Null(entity.AbsolutePath);
        Assert.Equal(EntityState.Added, _fixture.Context.Entry(entity).State);
    }

    // Contract check: stages a disk-backed upload;
    // A pass confirms file bytes are staged and cleared from the entity;
    // Failure means staging or database content handling is incorrect.
    [Fact]
    public async Task AddAsync_WhenDiskStorageIsSelected_StagesContentAndClearsDatabaseContent()
    {
        var entity = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: false);

        await _fixture.Repository.AddAsync(entity);

        Assert.Null(entity.Content);
        Assert.Equal(_content.LongLength, entity.SizeInBytes);
        Assert.NotNull(entity.AbsolutePath);
        Assert.Contains("test-user_", entity.AbsolutePath, StringComparison.Ordinal);
        Assert.EndsWith(".jpg.pending", Directory.GetFiles(Path.GetDirectoryName(entity.AbsolutePath)!).Single());
        Assert.False(File.Exists(entity.AbsolutePath));

        await _fixture.Context.SaveChangesAsync();
        _fixture.PendingOperations.Publish(_fixture.Context.ContextId.InstanceId);

        Assert.True(File.Exists(entity.AbsolutePath));
        Assert.Equal(_content, await File.ReadAllBytesAsync(entity.AbsolutePath));
    }

    // Contract check: handles cancellation while staging disk content;
    // A pass confirms the entity retains its original bytes after cancellation;
    // Failure means cancellation lost or changed the entity content.
    [Fact]
    public async Task AddAsync_WhenDiskStagingIsCancelled_RestoresEntityContent()
    {
        var entity = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: false);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => _fixture.Repository.AddAsync(entity, cancellation.Token));

        Assert.Equal(_content, entity.Content);
        Assert.Null(entity.AbsolutePath);
    }

    // Contract check: updates metadata without changing storage;
    // A pass confirms only the description and visibility are updated;
    // Failure means an unrelated field changed or a requested update was missed.
    [Fact]
    public async Task UpdateAsync_UpdatesOnlyDescriptionAndPublicFlagWhenStorageDoesNotChange()
    {
        var stored = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);
        stored.Id = Guid.NewGuid();
        stored.OriginalFileName = "original.jpg";
        _fixture.Context.UploadedFiles.Add(stored);
        await _fixture.Context.SaveChangesAsync();

        var update = RepositoryFixture.CreateEntity([7, 7, 7], isPublic: true, isSavedInDatabase: true);
        update.Id = stored.Id;
        update.OriginalFileName = "replacement.exe";
        update.Description = "Updated";
        update.IsPublic = true;

        var result = await _fixture.Repository.UpdateAsync(update);

        Assert.Same(stored, result);
        Assert.Equal("Updated", stored.Description);
        Assert.True(stored.IsPublic);
        Assert.Equal("original.jpg", stored.OriginalFileName);
        Assert.Equal("image/jpeg", stored.FileType);
        Assert.Equal(_content, stored.Content);
    }

    // Contract check: moves a disk-backed file into the database;
    // A pass confirms the old disk file remains until the queued deletion is published;
    // Failure means the file was deleted early or the storage move did not complete.
    [Fact]
    public async Task UpdateAsync_WhenMovingDiskFileToDatabase_QueuesDiskDeletionUntilPublish()
    {
        var oldDiskFile = _fixture.CreateStoredDiskFile(_content, isPublic: true);
        _fixture.Context.UploadedFiles.Add(oldDiskFile);
        await _fixture.Context.SaveChangesAsync();
        var oldPath = oldDiskFile.AbsolutePath!;
        var update = RepositoryFixture.CreateEntity(null, isPublic: true, isSavedInDatabase: true);
        update.Id = oldDiskFile.Id;
        update.Description = "Moved to database";

        var result = await _fixture.Repository.UpdateAsync(update);

        Assert.Same(oldDiskFile, result);
        Assert.True(oldDiskFile.IsSavedInDatabase);
        Assert.Null(oldDiskFile.AbsolutePath);
        Assert.Equal(_content, oldDiskFile.Content);
        Assert.True(File.Exists(oldPath));

        await _fixture.Context.SaveChangesAsync();
        _fixture.PendingOperations.Publish(_fixture.Context.ContextId.InstanceId);

        Assert.False(File.Exists(oldPath));
    }

    // Contract check: moves database content to disk;
    // A pass confirms the bytes are staged and become available on disk after publication;
    // Failure means the disk move lost content or published it incorrectly.
    [Fact]
    public async Task UpdateAsync_WhenMovingDatabaseFileToDisk_StagesAndPublishesContent()
    {
        var existing = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);
        existing.Id = Guid.NewGuid();
        _fixture.Context.UploadedFiles.Add(existing);
        await _fixture.Context.SaveChangesAsync();
        var update = RepositoryFixture.CreateEntity(null, isPublic: true, isSavedInDatabase: false);
        update.Id = existing.Id;
        update.Description = "Stored on disk";

        await _fixture.Repository.UpdateAsync(update);

        Assert.False(existing.IsSavedInDatabase);
        Assert.Null(existing.Content);
        Assert.NotNull(existing.AbsolutePath);
        Assert.True(File.Exists(existing.AbsolutePath + ".pending"));

        await _fixture.Context.SaveChangesAsync();
        _fixture.PendingOperations.Publish(_fixture.Context.ContextId.InstanceId);

        Assert.True(File.Exists(existing.AbsolutePath));
        Assert.Equal(_content, await File.ReadAllBytesAsync(existing.AbsolutePath));
    }

    // Contract check: updates a missing file;
    // A pass confirms the repository throws the expected not-found exception;
    // Failure means the missing target was handled incorrectly.
    [Fact]
    public async Task UpdateAsync_WhenTargetIsMissing_ThrowsNotFound()
    {
        var missing = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);
        missing.Id = Guid.NewGuid();

        await Assert.ThrowsAsync<CxException>(() => _fixture.Repository.UpdateAsync(missing));
    }

    // Contract check: handles missing disk content during an update;
    // A pass confirms the update throws and the storage flag remains unchanged;
    // Failure means the update accepted missing bytes or changed the storage flag.
    [Fact]
    public async Task UpdateAsync_WhenDiskContentIsMissing_ThrowsAndDoesNotChangeStorageFlag()
    {
        var existing = _fixture.CreateStoredDiskFile(_content, isPublic: true);
        _fixture.Context.UploadedFiles.Add(existing);
        await _fixture.Context.SaveChangesAsync();
        File.Delete(existing.AbsolutePath!);
        var update = RepositoryFixture.CreateEntity(null, isPublic: true, isSavedInDatabase: true);
        update.Id = existing.Id;

        await Assert.ThrowsAsync<InvalidOperationException>(() => _fixture.Repository.UpdateAsync(update));

        Assert.False(existing.IsSavedInDatabase);
    }

    // Contract check: removes a database-backed file;
    // A pass confirms the record is removed without queuing disk operations;
    // Failure means the record remains or unnecessary disk work was queued.
    [Fact]
    public async Task RemoveAsync_WhenFileIsStoredInDatabase_RemovesRecordWithoutDiskWork()
    {
        var entity = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);
        entity.Id = Guid.NewGuid();
        _fixture.Context.UploadedFiles.Add(entity);
        await _fixture.Context.SaveChangesAsync();

        await _fixture.Repository.RemoveAsync(entity);

        Assert.Equal(EntityState.Deleted, _fixture.Context.Entry(entity).State);
        Assert.Empty(Directory.GetFiles(_fixture.RootPath, "*", SearchOption.AllDirectories));
    }

    // Contract check: defers removal of a disk-backed file;
    // A pass confirms the physical file remains until publication and is then deleted;
    // Failure means the file was deleted prematurely or left behind.
    [Fact]
    public async Task RemoveAsync_WhenFileIsOnDisk_DeletesFileOnlyAfterPublish()
    {
        var entity = _fixture.CreateStoredDiskFile(_content, isPublic: true);
        _fixture.Context.UploadedFiles.Add(entity);
        await _fixture.Context.SaveChangesAsync();
        var path = entity.AbsolutePath!;

        await _fixture.Repository.RemoveAsync(entity);

        Assert.Equal(EntityState.Deleted, _fixture.Context.Entry(entity).State);
        Assert.True(File.Exists(path));
        _fixture.PendingOperations.Publish(_fixture.Context.ContextId.InstanceId);
        Assert.False(File.Exists(path));
    }

    // Contract check: removes a missing file;
    // A pass confirms the repository throws the expected not-found exception;
    // Failure means the missing target was handled incorrectly.
    [Fact]
    public async Task RemoveAsync_WhenTargetIsMissing_ThrowsNotFound()
    {
        var missing = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);
        missing.Id = Guid.NewGuid();

        await Assert.ThrowsAsync<CxException>(() => _fixture.Repository.RemoveAsync(missing));
    }

    // Contract check: filters public downloads by visibility;
    // A pass confirms the public file and its bytes are returned;
    // Failure means the public download returned the wrong file or content.
    [Fact]
    public async Task GetPublicForDownloadAsync_ReturnsPublicFileAndContent()
    {
        var publicFile = RepositoryFixture.CreateEntity(_content, isPublic: true, isSavedInDatabase: true);
        var privateFile = RepositoryFixture.CreateEntity([4], isPublic: false, isSavedInDatabase: true);
        privateFile.Id = Guid.NewGuid();
        privateFile.IsPublic = false;
        _fixture.Context.UploadedFiles.AddRange(publicFile, privateFile);
        await _fixture.Context.SaveChangesAsync();

        var result = await _fixture.Repository.GetPublicForDownloadAsync(publicFile.Id);
        var denied = await _fixture.Repository.GetPublicForDownloadAsync(privateFile.Id);

        Assert.NotNull(result);
        Assert.Equal(_content, result.Content);
        Assert.Null(denied);
    }

    // Contract check: filters private downloads by visibility;
    // A pass confirms the private file and its bytes are returned;
    // Failure means the private download returned the wrong file or content.
    [Fact]
    public async Task GetPrivateForDownloadAsync_ReturnsPrivateFileAndContent()
    {
        var privateFile = RepositoryFixture.CreateEntity(_content, isPublic: false, isSavedInDatabase: true);
        _fixture.Context.UploadedFiles.Add(privateFile);
        await _fixture.Context.SaveChangesAsync();

        var result = await _fixture.Repository.GetPrivateForDownloadAsync(privateFile.Id);

        Assert.NotNull(result);
        Assert.False(result.IsPublic);
        Assert.Equal(_content, result.Content);
    }

    // Contract check: reads disk content and checks unavailable content;
    // A pass confirms stored bytes are returned and missing content is rejected;
    // Failure means the download lost valid bytes or accepted missing content.
    [Fact]
    public async Task DownloadQueries_ReadDiskContentAndRejectMissingStorageContent()
    {
        var diskFile = _fixture.CreateStoredDiskFile(_content, isPublic: true);
        _fixture.Context.UploadedFiles.Add(diskFile);
        await _fixture.Context.SaveChangesAsync();

        var result = await _fixture.Repository.GetPublicForDownloadAsync(diskFile.Id);

        Assert.Equal(_content, result!.Content);

        var brokenDatabaseFile = RepositoryFixture.CreateEntity(null, isPublic: true, isSavedInDatabase: true);
        _fixture.Context.UploadedFiles.Add(brokenDatabaseFile);
        await _fixture.Context.SaveChangesAsync();
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _fixture.Repository.GetPublicForDownloadAsync(brokenDatabaseFile.Id));
    }

    // Contract check: handles missing file paths and missing physical files;
    // A pass confirms both unavailable disk files are rejected;
    // Failure means a download was returned without a usable disk file.
    [Fact]
    public async Task DownloadQueries_RejectDiskFileWithMissingPathOrMissingPhysicalFile()
    {
        var missingPath = _fixture.CreateStoredDiskFile(_content, isPublic: false);
        missingPath.AbsolutePath = null;
        _fixture.Context.UploadedFiles.Add(missingPath);
        var missingFile = _fixture.CreateStoredDiskFile(_content, isPublic: false);
        missingFile.Id = Guid.NewGuid();
        File.Delete(missingFile.AbsolutePath!);
        _fixture.Context.UploadedFiles.Add(missingFile);
        await _fixture.Context.SaveChangesAsync();

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _fixture.Repository.GetPrivateForDownloadAsync(missingPath.Id));
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _fixture.Repository.GetPrivateForDownloadAsync(missingFile.Id));
    }

    // Contract check: checks the unsupported list operation;
    // A pass confirms the repository throws NotImplementedException;
    // Failure means the unsupported operation contract changed.
    [Fact]
    public async Task GetAllAsync_IsNotImplemented()
    {
        await Assert.ThrowsAsync<NotImplementedException>(() => _fixture.Repository.GetAllAsync());
    }

    public void Dispose()
    {
        _fixture.Dispose();
    }
}
