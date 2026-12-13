using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using CruxSuits.Shared.DTOs.Files;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Files.Tests.IntegrationTests.Controllers.Files;

internal static class FilesApiTestHelpers
{
    public const string FilesUrl = "/api/v1/Files";
    public const string PrivateFilesUrl = "/internal/files";

    public static readonly byte[] TestImageBytes =
    [
        0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46,
        0x49, 0x46, 0x00, 0x01, 0x01, 0x00, 0x00, 0x01
    ];

    public static async Task<Guid> UploadAsync(
        HttpClient client,
        byte[] content,
        string fileName,
        bool isSavedInDatabase,
        bool isPublic,
        string? description = null)
    {
        var response = await UploadResponseAsync(client, content, fileName, isSavedInDatabase, isPublic, description);
        return response.Id;
    }

    public static async Task<UploadFileResponse> UploadResponseAsync(
        HttpClient client,
        byte[] content,
        string fileName,
        bool isSavedInDatabase,
        bool isPublic,
        string? description = null)
    {
        using var multipart = CreateUploadContent(content, fileName, isSavedInDatabase, isPublic, description);
        using var request = new HttpRequestMessage(HttpMethod.Post, FilesUrl) { Content = multipart };
        using var response = await client.SendAsync(request, TestAuthenticationMode.Service);
        var responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        Assert.True(response.StatusCode == HttpStatusCode.Created,
            $"Expected upload to return 201 Created but received {(int)response.StatusCode}: {responseBody}");

        var createdFile = await response.Content.ReadFromJsonAsync<UploadFileResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(createdFile);
        return createdFile;
    }

    public static MultipartFormDataContent CreateUploadContent(
        byte[] content,
        string fileName,
        bool isSavedInDatabase,
        bool isPublic,
        string? description = null)
    {
        var multipart = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(content);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(GetContentType(fileName));
        multipart.Add(fileContent, "File", fileName);
        multipart.Add(new StringContent(isSavedInDatabase.ToString()), "IsSavedInDatabase");
        multipart.Add(new StringContent(isPublic.ToString()), "IsPublic");
        if (description is not null)
            multipart.Add(new StringContent(description), "Description");

        return multipart;
    }

    public static async Task<HttpResponseMessage> SendAsync(
        HttpClient client,
        HttpMethod method,
        string uri,
        TestAuthenticationMode authenticationMode,
        HttpContent? content = null)
    {
        using var request = new HttpRequestMessage(method, uri) { Content = content };
        return await client.SendAsync(request, authenticationMode);
    }

    public static StringContent CreateUpdateContent(
        string? description,
        bool isPublic,
        bool isSavedInDatabase)
    {
        var payload = JsonSerializer.Serialize(new
        {
            Description = description,
            IsPublic = isPublic,
            IsSavedInDatabase = isSavedInDatabase
        });

        return new StringContent(payload, Encoding.UTF8, "application/json");
    }

    private static string GetContentType(string fileName) =>
        Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".jpg" or ".jpeg" => "image/jpeg",
            ".png" => "image/png",
            ".pdf" => "application/pdf",
            ".zip" => "application/zip",
            _ => "application/octet-stream"
        };
}
