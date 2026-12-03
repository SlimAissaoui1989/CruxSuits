using System.Net;
using System.Text.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Languages.StepDefinitions;

public sealed partial class LanguagesControllerSteps
{
    [When("the client creates language \"(.*)\" with English name \"(.*)\", native name \"(.*)\", and right-to-left set to (.*)")]
    public Task WhenClientCreatesLanguage(string languageId, string englishName, string nativeName, bool isRightToLeft) =>
        SendAsync(HttpMethod.Post, "/api/v1/Languages", new
        {
            Id = languageId,
            EnglishName = englishName,
            NativeName = nativeName,
            IsRightToLeft = isRightToLeft
        });

    [Then(@"^the created language ""([^""]+)"" can be retrieved with English name ""([^""]+)"", native name ""([^""]+)"", and right-to-left set to (true|false)$")]
    public async Task ThenCreatedLanguageCanBeRetrieved(string expectedId, string englishName, string nativeName, bool isRightToLeft)
    {
        using var createdJson = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(expectedId, GetString(createdJson.RootElement, "Id"));
        var location = _response.Headers.Location;
        Assert.NotNull(location);
        Assert.EndsWith($"/api/v1/Languages/{expectedId}", location.ToString(), StringComparison.OrdinalIgnoreCase);
        using var detailsResponse = await _fixture.Client.GetAsync(location);
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        using var detailsJson = JsonDocument.Parse(await detailsResponse.Content.ReadAsStringAsync());
        Assert.Equal(expectedId, GetString(detailsJson.RootElement, "Id"));
        Assert.Equal(englishName, GetString(detailsJson.RootElement, "EnglishName"));
        Assert.Equal(nativeName, GetString(detailsJson.RootElement, "NativeName"));
        var direction = detailsJson.RootElement.EnumerateObject().Single(property =>
            string.Equals(property.Name, "IsRightToLeft", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(isRightToLeft, direction.Value.GetBoolean());
    }
}
