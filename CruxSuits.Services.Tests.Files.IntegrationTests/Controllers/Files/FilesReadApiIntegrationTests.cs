using System.Net;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Files.Tests.IntegrationTests.Controllers.Files;

public sealed class FilesReadApiIntegrationTests(FilesServiceIntegrationFixture fixture)
{
    [Fact]
    public async Task UploadDatabaseStoredPublicImage_ThenPreview_ReturnsSavedImageInline()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, "integration-photo.jpg", true, true, "Integration test image");

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}/preview", TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/jpeg", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", response.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
        Assert.Equal("nosniff", response.Headers.GetValues("X-Content-Type-Options").Single());

        var savedFile = await GetFileAsync(fileId);
        Assert.True(savedFile.IsPublic);
        Assert.True(savedFile.IsSavedInDatabase);
        Assert.Equal("Integration test image", savedFile.Description);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, savedFile.Content);
        Assert.Null(savedFile.AbsolutePath);
    }

    [Fact]
    public async Task UploadDatabaseStoredFile_ThenPublicDownload_ReturnsOriginalBytesAndName()
    {
        const string fileName = "download-check.jpg";
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, fileName, true, true);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}/download", TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/jpeg", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(fileName, response.Content.Headers.ContentDisposition?.FileName?.Trim('"'));
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UploadDiskStoredFile_ThenServiceDownloadsPrivateContent()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, "disk-private.jpg", false, false);
        var savedFile = await GetFileAsync(fileId);

        Assert.False(savedFile.IsSavedInDatabase);
        Assert.Null(savedFile.Content);
        Assert.NotNull(savedFile.AbsolutePath);
        Assert.True(File.Exists(savedFile.AbsolutePath));
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await File.ReadAllBytesAsync(savedFile.AbsolutePath!, TestContext.Current.CancellationToken));
        Assert.Contains("integration-test-user_", Path.GetDirectoryName(savedFile.AbsolutePath)!);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.PrivateFilesUrl}/{fileId}/download", TestAuthenticationMode.Service);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task UploadDiskStoredPublicFile_ThenAnonymousDownload_ReturnsBytes()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, "public-disk.jpg", false, true);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}/download", TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PublicDownload_DoesNotExposePrivateFile()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, "private.jpg", true, false);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}/download", TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task PrivateDownload_DoesNotReturnPublicFile()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, "public.jpg", true, true);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.PrivateFilesUrl}/{fileId}/download", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Preview_RejectsFileTypeThatCannotBeDisplayedInBrowser()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(fixture.Client, [0x01, 0x02, 0x03], "archive.zip", true, true);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.FilesUrl}/{fileId}/preview", TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Fact]
    public async Task PrivatePreview_ReturnsNonPublicImageInline()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(
            fixture.Client, FilesApiTestHelpers.TestImageBytes, "private-preview.jpg", true, false);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.PrivateFilesUrl}/{fileId}/preview", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("image/jpeg", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", response.Content.Headers.ContentDisposition?.DispositionType);
        Assert.Equal(FilesApiTestHelpers.TestImageBytes, await response.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task PrivatePreview_RejectsFileTypeThatCannotBeDisplayedInBrowser()
    {
        var fileId = await FilesApiTestHelpers.UploadAsync(fixture.Client, [0x01, 0x02], "private-archive.zip", true, false);

        using var response = await fixture.Client.GetAsync($"{FilesApiTestHelpers.PrivateFilesUrl}/{fileId}/preview", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.UnsupportedMediaType, response.StatusCode);
    }

    [Theory]
    [InlineData("download")]
    [InlineData("preview")]
    public async Task PublicRead_ReturnsNotFoundForUnknownFile(string action)
    {
        using var response = await fixture.Client.GetAsync(
            $"{FilesApiTestHelpers.FilesUrl}/{Guid.NewGuid()}/{action}",
            TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("download")]
    [InlineData("preview")]
    public async Task PrivateRead_ReturnsNotFoundForUnknownFile(string action)
    {
        using var response = await fixture.Client.GetAsync(
            $"{FilesApiTestHelpers.PrivateFilesUrl}/{Guid.NewGuid()}/{action}",
            TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<UploadedFile> GetFileAsync(Guid id)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<FilesContext>();
        return await dbContext.UploadedFiles.AsNoTracking().SingleAsync(file => file.Id == id, TestContext.Current.CancellationToken);
    }
}
