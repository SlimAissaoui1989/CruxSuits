using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Files;
using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Tests.Files.BddTests.Features.Files.StepDefinitions;

[Binding]
public sealed partial class FilesControllerSteps
{
    private static readonly Lazy<Task<FilesBddFixture>> SharedFixture = new(async () =>
    {
        var fixture = new FilesBddFixture(seedSharedFiles: true);
        try
        {
            await fixture.InitializeAsync();
            return fixture;
        }
        catch
        {
            await fixture.DisposeAsync();
            throw;
        }
    }, LazyThreadSafetyMode.ExecutionAndPublication);
    private static readonly byte[] TestImageBytes = FilesBddFixture.TestImageBytes;
    private static readonly byte[] TestArchiveBytes = FilesBddFixture.TestArchiveBytes;

    private string _fileName = "bdd-file.jpg";
    private byte[] _fileBytes = TestImageBytes;
    private Guid _fileId = Guid.NewGuid();
    private bool _isPublic;
    private bool _isSavedInDatabase = true;
    private string? _description;
    private FilesBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private HttpResponseMessage? _uploadResponse;

    private HttpClient Client => _fixture.Client;

    [BeforeScenario("files")]
    public async Task StartFilesService(ScenarioContext scenarioContext)
    {
        if (scenarioContext.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal))
            _fixture = await SharedFixture.Value;
        else
        {
            _fixture = new FilesBddFixture();
            _ownsFixture = true;
            await _fixture.InitializeAsync();
        }
    }

    [AfterScenario("files")]
    public async Task StopFilesService()
    {
        _response?.Dispose();
        _uploadResponse?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [AfterTestRun]
    public static async Task StopSharedFixture()
    {
        if (SharedFixture.IsValueCreated && SharedFixture.Value.IsCompletedSuccessfully)
            await (await SharedFixture.Value).DisposeAsync();
    }

    private async Task CreateFileAsync(
        bool isSavedInDatabase,
        bool isPublic,
        string? fileName = null,
        byte[]? bytes = null,
        string? description = null)
    {
        _fileName = fileName ?? _fileName;
        _fileBytes = bytes ?? _fileBytes;
        _isSavedInDatabase = isSavedInDatabase;
        _isPublic = isPublic;
        _description = description;

        if (!_ownsFixture)
        {
            Assert.True(isSavedInDatabase && description is null);
            _fileId = _fixture.GetSharedFileId(_fileName, isPublic);
            return;
        }

        using var response = await UploadRequestAsync(
            _fileName, _fileBytes, isSavedInDatabase, isPublic, description);
        var body = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(response.StatusCode == HttpStatusCode.Created,
            $"Test setup upload expected 201 but received {(int)response.StatusCode}: {body}");

        var createdFile = await response.Content.ReadFromJsonAsync<UploadFileResponse>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(createdFile);
        _fileId = createdFile.Id;
    }

    private async Task<HttpResponseMessage> UploadRequestAsync(
        string fileName,
        byte[] bytes,
        bool isSavedInDatabase,
        bool isPublic,
        string? description = null)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "/api/v1/Files")
        {
            Content = CreateUploadContent(fileName, bytes, isSavedInDatabase, isPublic, description)
        };
        return await Client.SendAsync(request, TestAuthenticationMode.Service);
    }

    private static MultipartFormDataContent CreateUploadContent(string fileName, byte[] bytes,
        bool isSavedInDatabase, bool isPublic, string? description = null) =>
        FilesBddFixture.CreateUploadContent(fileName, bytes, isSavedInDatabase, isPublic, description);

    private Task PublicDownloadAsync() =>
        SendAsync(HttpMethod.Get, $"/api/v1/Files/{_fileId}/download", TestAuthenticationMode.Anonymous);

    private Task InternalDownloadAsync() =>
        SendAsync(HttpMethod.Get, $"/internal/files/{_fileId}/download", TestAuthenticationMode.Service);

    private Task PreviewAsync(bool isInternal)
    {
        var route = isInternal
            ? $"/internal/files/{_fileId}/preview"
            : $"/api/v1/Files/{_fileId}/preview";
        var authenticationMode = isInternal
            ? TestAuthenticationMode.Service
            : TestAuthenticationMode.Anonymous;

        return SendAsync(HttpMethod.Get, route, authenticationMode);
    }

    private Task UpdateFileAsync(string? description, bool isPublic, bool isSavedInDatabase) =>
        SendAsync(
            HttpMethod.Put,
            $"/api/v1/Files/{_fileId}",
            TestAuthenticationMode.Service,
            JsonContent.Create(new UpdateFileRequest
                {
                    Description = description,
                    IsPublic = isPublic,
                    IsSavedInDatabase = isSavedInDatabase
                },
                options: new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = null}));

    private async Task SendAsync(
        HttpMethod method,
        string uri,
        TestAuthenticationMode authenticationMode,
        HttpContent? content = null)
    {
        _response?.Dispose();
        using var request = new HttpRequestMessage(method, uri) { Content = content };
        _response = await Client.SendAsync(request, authenticationMode);
    }

    private async Task AssertDownloadedBytesAsync() =>
        Assert.Equal(_fileBytes, await _response!.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken));

    private void AssertInlinePreview()
    {
        Assert.Equal("image/jpeg", _response!.Content.Headers.ContentType?.MediaType);
        Assert.Equal("inline", _response.Content.Headers.ContentDisposition?.DispositionType);
    }

    private void AssertStatus(int statusCode) =>
        Assert.Equal((HttpStatusCode)statusCode, _response!.StatusCode);

}
