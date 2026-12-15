using System.Net;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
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

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updatedFile = await GetFileAsync(fileId);
        Assert.False(updatedFile.IsSavedInDatabase);
        Assert.Null(updatedFile.Content);
        Assert.NotNull(updatedFile.AbsolutePath);
        Assert.True(File.Exists(updatedFile.AbsolutePath));
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await File.ReadAllBytesAsync(updatedFile.AbsolutePath!, TestContext.Current.CancellationToken));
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

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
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
}
