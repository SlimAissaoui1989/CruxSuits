using System.Net;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Files.Tests.IntegrationTests.Controllers.Files;

public sealed class FilesWriteApiIntegrationTests(FilesServiceIntegrationFixture fixture)
{
    [Fact]
    public async Task Upload_RejectsEmptyFile()
    {
        using var content = FilesApiTestHelpers.CreateUploadContent([], "empty.jpg", true, true);
        using var response = await FilesApiTestHelpers.SendAsync(
            fixture.Client,
            HttpMethod.Post,
            FilesApiTestHelpers.FilesUrl,
            TestAuthenticationMode.Service,
            content);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenFileDoesNotExist()
    {
        using var response = await fixture.Client.PutAsync(
            $"{FilesApiTestHelpers.FilesUrl}/{Guid.NewGuid()}",
            new { Description = "Missing file", IsPublic = true, IsSavedInDatabase = true },
            TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenFileDoesNotExist()
    {
        using var response = await fixture.Client.DeleteAsync(
            $"{FilesApiTestHelpers.FilesUrl}/{Guid.NewGuid()}",
            TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
