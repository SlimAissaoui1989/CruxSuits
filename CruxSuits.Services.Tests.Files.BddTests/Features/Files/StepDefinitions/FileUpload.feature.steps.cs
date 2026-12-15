using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Files;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Tests.Files.BddTests.Features.Files.StepDefinitions;

public sealed partial class FilesControllerSteps
{
    [Given("the Files API is available")]
    public void GivenFilesApiIsAvailable() => Assert.NotNull(Client);

    [Given("I have a JPEG image named \"(.*)\"")]
    public void GivenIHaveJpegImage(string fileName)
    {
        _fileName = fileName;
        _fileBytes = TestImageBytes;
    }

    [When("I upload the image for database storage and public access")]
    public async Task WhenIUploadTheImage()
    {
        _isSavedInDatabase = true;
        _isPublic = true;
        _uploadResponse = await UploadRequestAsync(_fileName, _fileBytes, _isSavedInDatabase, _isPublic);
    }

    [Then("the upload response status is (\\d+)")]
    public void ThenUploadResponseStatusIs(int statusCode) =>
        Assert.Equal((HttpStatusCode)statusCode, _uploadResponse!.StatusCode);

    [Then("the upload response contains the original file name \"(.*)\"")]
    public async Task ThenUploadResponseContainsOriginalFileName(string expectedFileName)
    {
        var createdFile = await _uploadResponse!.Content.ReadFromJsonAsync<UploadFileResponse>(
            TestContext.Current.CancellationToken);
        Assert.NotNull(createdFile);
        _fileId = createdFile.Id;
        Assert.Equal(expectedFileName, createdFile.OriginalFileName);
    }

    [When("an anonymous client downloads the uploaded file")]
    public Task WhenAnonymousClientDownloadsUploadedFile() => PublicDownloadAsync();

    [Then("the downloaded bytes match the uploaded image")]
    public Task ThenDownloadedBytesMatchUploadedImage() => AssertDownloadedBytesAsync();

    [When("I upload an empty file")]
    public async Task WhenIUploadAnEmptyFile()
    {
        _fileName = "empty.jpg";
        _fileBytes = [];
        _uploadResponse = await UploadRequestAsync(_fileName, _fileBytes, true, true);
    }
}
