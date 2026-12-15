using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.ReferenceDatas.CurrencyName;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.CurrencyNames;

public sealed class CurrencyNamesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CurrencyNamesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task GetAll_ReturnsAllSeededTranslationsForCurrency()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/USD/names", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<CurrencyNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(3, names.Length);
        Assert.Contains(names, name =>
            name.LanguageId == "en"
            && name.LanguageName == "English (English)"
            && name.Name == "US Dollar");
        Assert.Contains(names, name =>
            name.LanguageId == "fr"
            && name.LanguageName == "French (Français)"
            && name.Name == "dollar des États-Unis");
        Assert.Contains(names, name =>
            name.LanguageId == "ar"
            && name.LanguageName == "Arabic (العربية)"
            && name.Name == "دولار أمريكي");
    }

    [Theory]
    [InlineData("en", "English (English)", "US Dollar")]
    [InlineData("fr", "French (Français)", "dollar des États-Unis")]
    [InlineData("ar", "Arabic (العربية)", "دولار أمريكي")]
    public async Task GetByLanguage_ReturnsSeededTranslation(
        string languageId,
        string languageName,
        string name)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Currencies/USD/names/{languageId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var translation = await response.Content.ReadFromJsonAsync<CurrencyNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(translation);
        Assert.Equal(languageId, translation.LanguageId);
        Assert.Equal(languageName, translation.LanguageName);
        Assert.Equal(name, translation.Name);
    }

    [Fact]
    public async Task GetAll_ReturnsNotFoundWhenCurrencyDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/ZZZ/names", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyListWhenSeededCurrencyHasNoTranslations()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/QXZ/names", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var translations = await response.Content.ReadFromJsonAsync<CurrencyNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(translations);
        Assert.Empty(translations);
    }

    [Fact]
    public async Task GetByLanguage_ReturnsNotFoundWhenSeededCurrencyHasNoTranslationForLanguage()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Currencies/QXZ/names/fr", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
