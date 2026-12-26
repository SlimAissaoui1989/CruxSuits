using System.Net;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Files.Infrastructure.Storage;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Files.Tests.IntegrationTests.Controllers.Files;

public sealed class FilesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly FilesServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync(TestContext.Current.CancellationToken);

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Upload_ReturnsCreatedAndPersistsFileMetadata()
    {
        var response = await FilesApiTestHelpers.UploadResponseAsync(
            _fixture.Client,
            FilesApiTestHelpers.TestImageBytes,
            "isolated-upload.jpg",
            isSavedInDatabase: true,
            isPublic: false,
            description: "Created file");

        Assert.NotEqual(Guid.Empty, response.Id);
        Assert.Equal("isolated-upload.jpg", response.OriginalFileName);
        Assert.Equal("image/jpeg", response.FileType);
        Assert.Equal("Created file", response.Description);
        Assert.False(response.IsPublic);
        Assert.True(response.IsSavedInDatabase);

        var savedFile = await GetFileAsync(response.Id);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, savedFile.Content);
        Assert.Null(savedFile.AbsolutePath);
    }

    [Fact]
    public async Task Update_ChangesAllowedMetadataAndPreservesFileContent()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            _fixture.Client,
            FilesApiTestHelpers.TestImageBytes,
            "metadata.jpg",
            isSavedInDatabase: true,
            isPublic: true,
            description: "Before update");

        using var content = FilesApiTestHelpers.CreateUpdateContent("After update", isPublic: false, isSavedInDatabase: true);
        using var response = await FilesApiTestHelpers.SendAsync(
            _fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, content);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updatedFile = await GetFileAsync(fileId);
        Assert.Equal("After update", updatedFile.Description);
        Assert.False(updatedFile.IsPublic);
        Assert.True(updatedFile.IsSavedInDatabase);
        Assert.Equal("metadata.jpg", updatedFile.OriginalFileName);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, updatedFile.Content);
    }

    [Fact]
    public async Task Update_DatabaseToDisk_MovesContentToDiskAfterCommit()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            _fixture.Client, FilesApiTestHelpers.TestImageBytes, "database-to-disk.jpg", true, false);

        using var content = FilesApiTestHelpers.CreateUpdateContent("Moved to disk", isPublic: false, isSavedInDatabase: false);
        using var response = await FilesApiTestHelpers.SendAsync(
            _fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, content);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updatedFile = await GetFileAsync(fileId);
        Assert.False(updatedFile.IsSavedInDatabase);
        Assert.Null(updatedFile.Content);
        Assert.NotNull(updatedFile.AbsolutePath);
        Assert.True(File.Exists(updatedFile.AbsolutePath));
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await File.ReadAllBytesAsync(updatedFile.AbsolutePath!, TestContext.Current.CancellationToken));
        Assert.Equal(0, await GetPendingMoveCountAsync(_fixture, fileId));
    }

    [Fact]
    public async Task Update_DatabaseToDisk_DiskWriteFailureKeepsDatabaseCopyAndRecoveryRetries()
    {
        var writer = new ControlledFileStorageWriter { FailWrites = true };
        var fixture = await CreateFixtureAsync(writer);
        try
        {
            var fileId = await FilesApiTestHelpers.UploadAsync(
                fixture.Client, FilesApiTestHelpers.TestImageBytes, "disk-write-failure.jpg", true, false);

            using var update = FilesApiTestHelpers.CreateUpdateContent("Pending move", false, false);
            using var response = await FilesApiTestHelpers.SendAsync(
                fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, update);

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            var databaseCopy = await GetFileAsync(fixture, fileId);
            Assert.True(databaseCopy.IsSavedInDatabase);
            Assert.Equal(FilesApiTestHelpers.TestImageBytes, databaseCopy.Content);
            Assert.Equal(1, await GetPendingMoveCountAsync(fixture, fileId));

            writer.FailWrites = false;
            await RecoverPendingMovesAsync(fixture);

            var recoveredFile = await GetFileAsync(fixture, fileId);
            Assert.False(recoveredFile.IsSavedInDatabase);
            Assert.Null(recoveredFile.Content);
            Assert.Equal(FilesApiTestHelpers.TestImageBytes,
                await File.ReadAllBytesAsync(recoveredFile.AbsolutePath!, TestContext.Current.CancellationToken));
            Assert.Equal(0, await GetPendingMoveCountAsync(fixture, fileId));
        }
        finally
        {
            await fixture.DisposeAsync();
        }
    }

    [Fact]
    public async Task Update_DatabaseToDisk_FinalSaveFailureLeavesPendingCopyForRecovery()
    {
        var writer = new ControlledFileStorageWriter();
        var saveInterceptor = new FailFinalStorageMoveSaveInterceptor();
        var fixture = await CreateFixtureAsync(writer, saveInterceptor);
        try
        {
            var fileId = await FilesApiTestHelpers.UploadAsync(
                fixture.Client, FilesApiTestHelpers.TestImageBytes, "final-save-failure.jpg", true, false);

            using var update = FilesApiTestHelpers.CreateUpdateContent("Pending move", false, false);
            using var response = await FilesApiTestHelpers.SendAsync(
                fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, update);

            Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
            var pendingFile = await GetFileAsync(fixture, fileId);
            Assert.True(pendingFile.IsSavedInDatabase);
            Assert.Equal(FilesApiTestHelpers.TestImageBytes, pendingFile.Content);
            Assert.Equal(FilesApiTestHelpers.TestImageBytes,
                await File.ReadAllBytesAsync(saveInterceptor.DestinationPath!, TestContext.Current.CancellationToken));
            Assert.Equal(1, await GetPendingMoveCountAsync(fixture, fileId));

            await RecoverPendingMovesAsync(fixture);

            var recoveredFile = await GetFileAsync(fixture, fileId);
            Assert.False(recoveredFile.IsSavedInDatabase);
            Assert.Null(recoveredFile.Content);
            Assert.Equal(0, await GetPendingMoveCountAsync(fixture, fileId));
        }
        finally
        {
            await fixture.DisposeAsync();
        }
    }

    [Fact]
    public async Task Update_DatabaseToDisk_ConcurrentDeleteWaitsForMoveAndRemovesDiskCopy()
    {
        var writer = new ControlledFileStorageWriter { PauseWrites = true };
        var fixture = await CreateFixtureAsync(writer);
        try
        {
            var fileId = await FilesApiTestHelpers.UploadAsync(
                fixture.Client, FilesApiTestHelpers.TestImageBytes, "concurrent-delete.jpg", true, false);

            using var updateContent = FilesApiTestHelpers.CreateUpdateContent("Move", false, false);
            var updateTask = FilesApiTestHelpers.SendAsync(
                fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, updateContent);
            await writer.WriteStarted.Task.WaitAsync(TimeSpan.FromSeconds(15), TestContext.Current.CancellationToken);

            var deleteTask = fixture.Client.DeleteAsync(
                $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service);
            writer.ReleaseWrite.TrySetResult();

            using var updateResponse = await updateTask;
            using var deleteResponse = await deleteTask;
            Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
            Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
            Assert.False(await FileExistsInDatabaseAsync(fixture, fileId));
            Assert.False(File.Exists(writer.LastDestinationPath));
        }
        finally
        {
            writer.ReleaseWrite.TrySetResult();
            await fixture.DisposeAsync();
        }
    }

    [Fact]
    public async Task Update_DiskToDatabase_PersistsContentAndDeletesOldDiskFileAfterCommit()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            _fixture.Client, FilesApiTestHelpers.TestImageBytes, "disk-to-database.jpg", false, false);
        var originalFile = await GetFileAsync(fileId);
        var oldPath = originalFile.AbsolutePath!;
        Assert.True(File.Exists(oldPath));

        using var content = FilesApiTestHelpers.CreateUpdateContent("Moved to database", isPublic: false, isSavedInDatabase: true);
        using var response = await FilesApiTestHelpers.SendAsync(
            _fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, content);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        var updatedFile = await GetFileAsync(fileId);
        Assert.True(updatedFile.IsSavedInDatabase);
        Assert.Null(updatedFile.AbsolutePath);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, updatedFile.Content);
        Assert.False(File.Exists(oldPath));
    }

    [Fact]
    public async Task Update_RejectsAttemptsToChangeFileContent()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            _fixture.Client, FilesApiTestHelpers.TestImageBytes, "immutable-content.jpg", true, true);
        using var content = new StringContent(
            "{\"Description\":\"Changed\",\"IsPublic\":true,\"IsSavedInDatabase\":true,\"Content\":\"bmV3\"}",
            System.Text.Encoding.UTF8,
            "application/json");

        using var response = await FilesApiTestHelpers.SendAsync(
            _fixture.Client, HttpMethod.Put, $"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service, content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, (await GetFileAsync(fileId)).Content);
    }

    [Fact]
    public async Task Remove_DatabaseStoredFile_DeletesDatabaseRecord()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            _fixture.Client, FilesApiTestHelpers.TestImageBytes, "remove-from-database.jpg", true, true);

        using var response = await _fixture.Client.DeleteAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await FileExistsInDatabaseAsync(fileId));
    }

    [Fact]
    public async Task Remove_DiskStoredFile_DeletesDatabaseRecordAndDiskContent()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            _fixture.Client, FilesApiTestHelpers.TestImageBytes, "remove-from-disk.jpg", false, false);
        var savedFile = await GetFileAsync(fileId);
        var path = savedFile.AbsolutePath!;
        Assert.True(File.Exists(path));

        using var response = await _fixture.Client.DeleteAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.False(await FileExistsInDatabaseAsync(fileId));
        Assert.False(File.Exists(path));
    }

    private async Task<UploadedFile> GetFileAsync(Guid id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FilesContext>();
        return await context.UploadedFiles.AsNoTracking().SingleAsync(file => file.Id == id, TestContext.Current.CancellationToken);
    }

    private async Task<bool> FileExistsInDatabaseAsync(Guid id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FilesContext>();
        return await context.UploadedFiles.AnyAsync(file => file.Id == id, TestContext.Current.CancellationToken);
    }

    private static async Task<FilesServiceIntegrationFixture> CreateFixtureAsync(
        IFileStorageWriter writer,
        ISaveChangesInterceptor? saveChangesInterceptor = null)
    {
        var fixture = new FilesServiceIntegrationFixture(writer, saveChangesInterceptor);
        await fixture.InitializeAsync(TestContext.Current.CancellationToken);
        return fixture;
    }

    private static async Task<UploadedFile> GetFileAsync(FilesServiceIntegrationFixture fixture, Guid id)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FilesContext>();
        return await context.UploadedFiles.AsNoTracking().SingleAsync(
            file => file.Id == id, TestContext.Current.CancellationToken);
    }

    private static async Task<int> GetPendingMoveCountAsync(FilesServiceIntegrationFixture fixture, Guid id)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FilesContext>();
        return await context.PendingUploadedFileStorageMoves.CountAsync(
            move => move.UploadedFileId == id, TestContext.Current.CancellationToken);
    }

    private static async Task RecoverPendingMovesAsync(FilesServiceIntegrationFixture fixture)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var repository = scope.ServiceProvider.GetRequiredService<IUploadedFileRepository>();
        await repository.RecoverPendingDiskMovesAsync(TestContext.Current.CancellationToken);
    }

    private static async Task<bool> FileExistsInDatabaseAsync(FilesServiceIntegrationFixture fixture, Guid id)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FilesContext>();
        return await context.UploadedFiles.AnyAsync(
            file => file.Id == id, TestContext.Current.CancellationToken);
    }
}

internal sealed class ControlledFileStorageWriter : IFileStorageWriter
{
    private readonly LocalFileStorageWriter _inner = new();

    public bool FailWrites { get; set; }
    public bool PauseWrites { get; set; }
    public string? LastDestinationPath { get; private set; }
    public TaskCompletionSource WriteStarted { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);
    public TaskCompletionSource ReleaseWrite { get; } = new(TaskCreationOptions.RunContinuationsAsynchronously);

    public async Task WriteAndVerifyAsync(string destinationPath, byte[] content, CancellationToken cancellationToken)
    {
        LastDestinationPath = destinationPath;
        if (FailWrites)
            throw new IOException("Injected disk write failure.");

        if (PauseWrites)
        {
            WriteStarted.TrySetResult();
            await ReleaseWrite.Task.WaitAsync(cancellationToken);
        }

        await _inner.WriteAndVerifyAsync(destinationPath, content, cancellationToken);
    }

    public void DeleteIfExists(string path) => _inner.DeleteIfExists(path);
}

internal sealed class FailFinalStorageMoveSaveInterceptor : SaveChangesInterceptor
{
    private int _shouldFail = 1;

    public string? DestinationPath { get; private set; }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        var context = eventData.Context;
        var isFinalStorageMove = context?.ChangeTracker.Entries<PendingUploadedFileStorageMove>()
                .Any(entry => entry.State == EntityState.Deleted) == true
            && context.ChangeTracker.Entries<UploadedFile>()
                .Any(entry => entry.State == EntityState.Modified
                    && !entry.Entity.IsSavedInDatabase
                    && entry.Entity.Content is null);

        if (isFinalStorageMove && Interlocked.Exchange(ref _shouldFail, 0) == 1)
        {
            DestinationPath = context!.ChangeTracker.Entries<PendingUploadedFileStorageMove>()
                .Single(entry => entry.State == EntityState.Deleted)
                .Entity.DestinationPath;
            return ValueTask.FromException<InterceptionResult<int>>(
                new DbUpdateException("Injected final storage-move save failure."));
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }
}
