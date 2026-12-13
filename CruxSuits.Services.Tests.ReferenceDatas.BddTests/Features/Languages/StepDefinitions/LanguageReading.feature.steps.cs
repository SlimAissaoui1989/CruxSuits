using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Languages.StepDefinitions;

public sealed partial class LanguagesControllerSteps
{
    [When("the client lists languages")]
    public async Task WhenClientListsLanguages() => _response = await _fixture.Client.GetAsync("/api/v1/Languages", TestAuthenticationMode.User);

    [When("the client requests language \"(.*)\"")]
    public async Task WhenClientRequestsLanguage(string languageId) =>
        _response = await _fixture.Client.GetAsync($"/api/v1/Languages/{languageId}", TestAuthenticationMode.User);

    [Then("the language list contains \"(.*)\", \"(.*)\" and \"(.*)\"")]
    public async Task ThenLanguageListContains(string firstId, string secondId, string thirdId)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var languages = JsonSerializer.Deserialize<List<LanguageResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(languages);
        var ids = languages.Select(language => language.Id).ToHashSet(StringComparer.OrdinalIgnoreCase);
        Assert.Contains(firstId, ids);
        Assert.Contains(secondId, ids);
        Assert.Contains(thirdId, ids);
    }

    [Then("the language details contain id \"(.*)\", English name \"(.*)\", native name \"(.*)\", and right-to-left set to (.*)")]
    public async Task ThenLanguageDetailsContainFields(string languageId, string englishName, string nativeName, bool isRightToLeft)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var language = JsonSerializer.Deserialize<LanguageDetailsResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(language);
        Assert.Equal(languageId, language.Id);
        Assert.Equal(englishName, language.EnglishName);
        Assert.Equal(nativeName, language.NativeName);
        Assert.Equal(isRightToLeft, language.IsRightToLeft);
    }
}
