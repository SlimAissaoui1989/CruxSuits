using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.ReferenceDatas;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.CountryNames;

public sealed class CountryNamesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CountryNamesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task GetAll_ReturnsAllSeededTranslationsForCountry()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/US/names", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<CountryNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(3, names.Length);
        Assert.Contains(names, name =>
            name.CountryId == "US"
            && name.LanguageId == "en"
            && name.LanguageName == "English"
            && name.Name == "United States"
            && name.Nationality == "American");
        Assert.Contains(names, name =>
            name.CountryId == "US"
            && name.LanguageId == "fr"
            && name.LanguageName == "Français"
            && name.Name == "États-Unis"
            && name.Nationality == "Américain");
        Assert.Contains(names, name =>
            name.CountryId == "US"
            && name.LanguageId == "ar"
            && name.LanguageName == "العربية"
            && name.Name == "الولايات المتحدة"
            && name.Nationality == "أمريكي");
    }

    [Theory]
    [InlineData("en", "English", "United States", "American")]
    [InlineData("fr", "Français", "États-Unis", "Américain")]
    [InlineData("ar", "العربية", "الولايات المتحدة", "أمريكي")]
    public async Task GetByLanguage_ReturnsSeededTranslation(
        string languageId,
        string languageName,
        string name,
        string nationality)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Countries/US/names/{languageId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var translation = await response.Content.ReadFromJsonAsync<CountryNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(translation);
        Assert.Equal("US", translation.CountryId);
        Assert.Equal(languageId, translation.LanguageId);
        Assert.Equal(languageName, translation.LanguageName);
        Assert.Equal(name, translation.Name);
        Assert.Equal(nationality, translation.Nationality);
    }

    [Fact]
    public async Task GetAll_ReturnsNotFoundWhenCountryDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/XX/names", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyListWhenSeededCountryHasNoTranslations()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/QJ/names", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var translations = await response.Content.ReadFromJsonAsync<CountryNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(translations);
        Assert.Empty(translations);
    }

    [Fact]
    public async Task GetByLanguage_ReturnsNotFoundWhenSeededCountryHasNoTranslationForLanguage()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Countries/QJ/names/fr", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetCatalog_ReturnsTranslationsForAllCountries()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/CountryNames", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<CountryNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(6, names.Length);
        Assert.Contains(names, name => name.CountryId == "US" && name.LanguageId == "en"
            && name.LanguageName == "English" && name.Name == "United States" && name.Nationality == "American");
        Assert.Contains(names, name => name.CountryId == "TN" && name.LanguageId == "fr"
            && name.LanguageName == "Français" && name.Name == "Tunisie" && name.Nationality == "Tunisien");
    }
}
