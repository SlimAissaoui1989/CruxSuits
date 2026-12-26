using System.Net;
using CruxSuits.Services.Files.Tests.IntegrationTests.Controllers.Files;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Files.Tests.IntegrationTests.Controllers.Files;

public sealed class FilesAuthorizationApiIntegrationTests(FilesServiceIntegrationFixture fixture)
{
    private const string UploadUrl = "/api/v1/Files";
    private const string UpdateUrl = "/api/v1/Files/00000000-0000-0000-0000-000000000001";
    private const string RemoveUrl = "/api/v1/Files/00000000-0000-0000-0000-000000000001";
    private const string PrivateDownloadUrl = "/internal/files/00000000-0000-0000-0000-000000000001/download";
    private const string PrivatePreviewUrl = "/internal/files/00000000-0000-0000-0000-000000000001/preview";

    [Theory]
    [InlineData("POST", UploadUrl)]
    [InlineData("PUT", UpdateUrl)]
    [InlineData("DELETE", RemoveUrl)]
    [InlineData("GET", PrivateDownloadUrl)]
    [InlineData("GET", PrivatePreviewUrl)]
    public async Task AnonymousRequest_ToProtectedEndpoint_ReturnsUnauthorized(string method, string url)
    {
        using var response = await FilesApiTestHelpers.SendAsync(
            fixture.Client, new HttpMethod(method), url, TestAuthenticationMode.Anonymous);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", UploadUrl)]
    [InlineData("PUT", UpdateUrl)]
    [InlineData("DELETE", RemoveUrl)]
    [InlineData("GET", PrivateDownloadUrl)]
    [InlineData("GET", PrivatePreviewUrl)]
    public async Task UserRequest_ToServiceOnlyEndpoint_ReturnsForbidden(string method, string url)
    {
        using var response = await FilesApiTestHelpers.SendAsync(
            fixture.Client, new HttpMethod(method), url, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Theory]
    [InlineData("POST", UploadUrl, HttpStatusCode.Created)]
    [InlineData("PUT", UpdateUrl, HttpStatusCode.NoContent)]
    [InlineData("DELETE", RemoveUrl, HttpStatusCode.NoContent)]
    [InlineData("GET", PrivateDownloadUrl, HttpStatusCode.OK)]
    [InlineData("GET", PrivatePreviewUrl, HttpStatusCode.OK)]
    public async Task ServiceRequest_ToProtectedEndpoint_ReturnsExpectedStatus(
        string method,
        string url,
        HttpStatusCode expectedStatus)
    {
        await using var isolatedFixture = new FilesServiceIntegrationFixture();
        await isolatedFixture.InitializeAsync(TestContext.Current.CancellationToken);

        if (method == "POST")
        {
            var created = await FilesApiTestHelpers.UploadResponseAsync(
                isolatedFixture.Client,
                FilesApiTestHelpers.TestImageBytes,
                "authorized-upload.jpg",
                isSavedInDatabase: true,
                isPublic: false);

            Assert.NotEqual(Guid.Empty, created.Id);
            return;
        }

        var fileId = await FilesApiTestHelpers.UploadAsync(
            isolatedFixture.Client,
            FilesApiTestHelpers.TestImageBytes,
            "authorized-private.jpg",
            isSavedInDatabase: true,
            isPublic: false);
        var requestUri = method switch
        {
            "PUT" => $"{UploadUrl}/{fileId}",
            "DELETE" => $"{UploadUrl}/{fileId}",
            "GET" when url == PrivateDownloadUrl => $"{FilesApiTestHelpers.PrivateFilesUrl}/{fileId}/download",
            "GET" => $"{FilesApiTestHelpers.PrivateFilesUrl}/{fileId}/preview",
            _ => throw new ArgumentOutOfRangeException(nameof(method), method, "Unsupported HTTP method.")
        };

        using var content = method == "PUT"
            ? FilesApiTestHelpers.CreateUpdateContent("Authorized update", isPublic: false, isSavedInDatabase: true)
            : null;
        using var response = await FilesApiTestHelpers.SendAsync(
            isolatedFixture.Client, new HttpMethod(method), requestUri, TestAuthenticationMode.Service, content);

        Assert.Equal(expectedStatus, response.StatusCode);
    }
}
