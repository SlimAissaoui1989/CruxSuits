using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Localization;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Localities;

public sealed class LocalityAutocompleteReadApiIntegrationTests
{
    private const string Url = "/api/v1/Localities/Autocomplete";

    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalityAutocompleteReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task Autocomplete_RanksLocalityMatchFirstAndReturnsDisplayLabel()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Url}?q=sfax%20tun");
        request.Headers.AcceptLanguage.ParseAdd("en");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var suggestions = await response.Content.ReadFromJsonAsync<LocalitySuggestionResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(suggestions);
        var suggestion = Assert.Single(suggestions);
        Assert.Equal("TN-SF-SFX", suggestion.LocalityId);
        Assert.Equal("Sfax, Sfax Governorate, Tunisia", suggestion.DisplayLabel);
    }

    [Fact]
    public async Task Autocomplete_MatchesPartialNamesAndReturnsLocalizedContext()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var catalog = scope.ServiceProvider.GetRequiredService<ILanguageCatalogProvider>();
        var repository = scope.ServiceProvider.GetRequiredService<CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories.ILanguageRepository>();
        await catalog.RefreshAsync(repository, TestContext.Current.CancellationToken);

        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Url}?q=bar%2C%20tunis%20tunisia");
        request.Headers.AcceptLanguage.ParseAdd("ar");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var suggestions = await response.Content.ReadFromJsonAsync<List<LocalitySuggestionResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(suggestions);
        var bardo = Assert.Single(suggestions, item => item.Id == "TN-TU-BRD");
        Assert.Equal(("BRD", "باردو"), (bardo.Code, bardo.Name));
        Assert.Equal(("TN-TU", "TU", "ولاية تونس"), (bardo.AdministrativeAreaId, bardo.AdministrativeAreaCode, bardo.AdministrativeAreaName));
        Assert.Equal(("TN", "تونس"), (bardo.CountryId, bardo.CountryName));
    }

    [Theory]
    [InlineData("tunisia", 2)]
    [InlineData("bardo%20sfax", 0)]
    public async Task Autocomplete_ReturnsExpectedSuggestionCount(string query, int expectedCount)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"{Url}?q={query}");
        request.Headers.AcceptLanguage.ParseAdd("en");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var suggestions = await response.Content.ReadFromJsonAsync<List<LocalitySuggestionResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(suggestions);
        Assert.Equal(expectedCount, suggestions.Count);
    }
}
