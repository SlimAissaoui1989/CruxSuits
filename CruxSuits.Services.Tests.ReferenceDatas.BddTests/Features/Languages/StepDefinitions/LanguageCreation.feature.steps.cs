using System.Text.Json;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Languages.StepDefinitions;

public sealed partial class LanguagesControllerSteps
{
    [When("the client creates language \"(.*)\" with English name \"(.*)\", native name \"(.*)\", and right-to-left set to (.*)")]
    public async Task WhenClientCreatesLanguage(string languageId, string englishName, string nativeName, bool isRightToLeft) =>
        _response = await _fixture.Client.PostAsync("/api/v1/Languages", new
            {
                Id = languageId,
                EnglishName = englishName,
                NativeName = nativeName,
                IsRightToLeft = isRightToLeft
            },
            TestAuthenticationMode.User);

    [Then(@"^the created language ""([^""]+)"" can be retrieved with English name ""([^""]+)"", native name ""([^""]+)"", and right-to-left set to (true|false)$")]
    public async Task ThenCreatedLanguageCanBeRetrieved(string expectedId, string englishName, string nativeName, bool isRightToLeft)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var createdLanguage = JsonSerializer.Deserialize<LanguageResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(createdLanguage);
        Assert.Equal(expectedId, createdLanguage.Id);
        var location = _response.Headers.Location;
        Assert.NotNull(location);
        Assert.EndsWith($"/api/v1/Languages/{expectedId}", location.ToString(), StringComparison.OrdinalIgnoreCase);
        var language = await _fixture.Client.GetAsJsonAsync<LanguageDetailsResponse>(location.ToString(), TestAuthenticationMode.User);
        Assert.NotNull(language);
        Assert.Equal(expectedId, language.Id);
        Assert.Equal(englishName, language.EnglishName);
        Assert.Equal(nativeName, language.NativeName);
        Assert.Equal(isRightToLeft, language.IsRightToLeft);
    }
}
