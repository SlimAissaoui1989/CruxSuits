using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Languages.StepDefinitions;

public sealed partial class LanguagesControllerSteps
{
    [When("the client updates language \"(.*)\" with English name \"(.*)\", native name \"(.*)\", and right-to-left set to (.*)")]
    public async Task WhenClientUpdatesLanguage(string languageId, string englishName, string nativeName, bool isRightToLeft) =>
        _response = await _fixture.Client.PutAsync($"/api/v1/Languages/{languageId}", new
            {
                EnglishName = englishName,
                NativeName = nativeName,
                IsRightToLeft = isRightToLeft
            },
            TestAuthenticationMode.User);

    [Then("the updated language details contain id \"(.*)\", English name \"(.*)\", native name \"(.*)\", and right-to-left set to (.*)")]
    public async Task ThenUpdatedLanguageDetailsContainFields(string languageId, string englishName, string nativeName, bool isRightToLeft)
    {
        Assert.Empty(await _response!.Content.ReadAsStringAsync());
        var language = await _fixture.Client.GetAsJsonAsync<LanguageDetailsResponse>(
            $"/api/v1/Languages/{languageId}", TestAuthenticationMode.User);
        Assert.NotNull(language);
        Assert.Equal(languageId, language.Id);
        Assert.Equal(englishName, language.EnglishName);
        Assert.Equal(nativeName, language.NativeName);
        Assert.Equal(isRightToLeft, language.IsRightToLeft);
    }
}
