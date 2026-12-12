using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Localization;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class LocalityAutocompleteApiIntegrationTests
{
    private const string Url = "/api/v1/Localities/Autocomplete";
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalityAutocompleteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Autocomplete_RanksLocalityMatchFirstAndReturnsDisplayLabel()
    {
        await EnsureAutocompleteLocationsExistAsync();
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Url}?q=sfax%20tun");
        request.Headers.AcceptLanguage.ParseAdd("en");
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        Assert.Equal("TN-SF-SFX", json.RootElement[0].GetProperty("LocalityId").GetString());
        Assert.Equal("Sfax, Sfax Governorate, Tunisia", json.RootElement[0].GetProperty("DisplayLabel").GetString());
    }

    [Fact]
    public async Task Autocomplete_MatchesPartialNamesAndReturnsLocalizedContext()
    {
        await EnsureAutocompleteLocationsExistAsync();
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var catalog = scope.ServiceProvider.GetRequiredService<ILanguageCatalogProvider>();
        var repository = scope.ServiceProvider.GetRequiredService<CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories.ILanguageRepository>();
        await catalog.RefreshAsync(repository, CancellationToken.None);

        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Url}?q=bar%2C%20tunis%20tunisia");
        request.Headers.AcceptLanguage.ParseAdd("ar");
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var suggestions = await response.Content.ReadFromJsonAsync<List<LocalitySuggestionResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(suggestions);
        var bardo = Assert.Single(suggestions, item => item.Id == "TN-TU-BRD");
        Assert.Equal(("BRD", "باردو"), (bardo.Code, bardo.Name));
        Assert.Equal(("TN-TU", "TU", "ولاية تونس"), (bardo.AdministrativeAreaId, bardo.AdministrativeAreaCode, bardo.AdministrativeAreaName));
        Assert.Equal(("TN", "تونس"), (bardo.CountryId, bardo.CountryName));
    }

    [Theory]
    [InlineData("tunisia", 10)]
    [InlineData("bardo%20sfax", 0)]
    public async Task Autocomplete_ReturnsExpectedSuggestionCount(string query, int expectedCount)
    {
        await EnsureAutocompleteLocationsExistAsync();
        using var response = await _fixture.Client.GetAsync($"{Url}?q={query}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var suggestions = await response.Content.ReadFromJsonAsync<List<LocalitySuggestionResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(suggestions);
        Assert.Equal(expectedCount, suggestions.Count);
    }

    private async Task EnsureAutocompleteLocationsExistAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        if (!await context.Languages.AnyAsync(language => language.Id == "en", TestContext.Current.CancellationToken))
            context.Languages.Add(new() { Id = "en", EnglishName = "English", NativeName = "English" });
        if (!await context.Languages.AnyAsync(language => language.Id == "ar", TestContext.Current.CancellationToken))
            context.Languages.Add(new() { Id = "ar", EnglishName = "Arabic", NativeName = "العربية", IsRightToLeft = true });
        if (!await context.Currencies.AnyAsync(currency => currency.Id == "TND", TestContext.Current.CancellationToken))
            context.Currencies.Add(new() { Id = "TND", NumericCode = "788" });
        if (!await context.Countries.AnyAsync(country => country.Id == "TN", TestContext.Current.CancellationToken))
            context.Countries.Add(new() { Id = "TN", Alpha3Code = "TUN", NumericCode = "788", CurrencyId = "TND" });
        if (!await context.AdministrativeAreas.AnyAsync(area => area.Id == "TN-SF", TestContext.Current.CancellationToken))
            context.AdministrativeAreas.Add(new() { Id = "TN-SF", CountryId = "TN", Code = "SF" });
        if (!await context.AdministrativeAreas.AnyAsync(area => area.Id == "TN-TU", TestContext.Current.CancellationToken))
            context.AdministrativeAreas.Add(new() { Id = "TN-TU", CountryId = "TN", Code = "TU" });
        if (!await context.Localities.AnyAsync(locality => locality.Id == "TN-SF-SFX", TestContext.Current.CancellationToken))
            context.Localities.Add(new() { Id = "TN-SF-SFX", AdministrativeAreaId = "TN-SF", Code = "SFX" });
        if (!await context.Localities.AnyAsync(locality => locality.Id == "TN-TU-BRD", TestContext.Current.CancellationToken))
            context.Localities.Add(new() { Id = "TN-TU-BRD", AdministrativeAreaId = "TN-TU", Code = "BRD" });
        context.CountryNames.AddRange(
            new() { CountryId = "TN", LanguageId = "en", Name = "Tunisia", Nationality = "Tunisian" },
            new() { CountryId = "TN", LanguageId = "ar", Name = "تونس", Nationality = "تونسي" });
        context.AdministrativeAreaNames.AddRange(
            new() { AdministrativeAreaId = "TN-SF", LanguageId = "en", Name = "Sfax Governorate" },
            new() { AdministrativeAreaId = "TN-TU", LanguageId = "ar", Name = "ولاية تونس" });
        context.LocalityNames.AddRange(
            new() { LocalityId = "TN-SF-SFX", LanguageId = "en", Name = "Sfax" },
            new() { LocalityId = "TN-TU-BRD", LanguageId = "ar", Name = "باردو" });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?q=b")]
    public async Task Autocomplete_RejectsMissingOrShortQuery(string queryString)
    {
        using var response = await _fixture.Client.GetAsync(Url + queryString, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
