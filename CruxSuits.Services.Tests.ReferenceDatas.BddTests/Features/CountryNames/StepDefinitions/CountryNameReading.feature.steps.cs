using System.Text.Json;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.CountryNames.StepDefinitions;

public sealed partial class CountryNamesSteps
{
    List<CountryNameResponse>? _names;

    [Given("country \"(.*)\" does not exist")]
    public async Task GivenCountryDoesNotExist(string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();

        Assert.False(await context.Countries.AnyAsync(country => country.Id == countryId));
    }

    [Given("country \"(.*)\" exists without translations")]
    public async Task GivenCountryExistsWithoutTranslations(string countryId)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var country = await context.Countries.SingleOrDefaultAsync(country => country.Id == countryId);

        if (country is null)
        {
            context.Countries.Add(new Country
            {
                Id = countryId,
                Alpha3Code = "QXZ",
                NumericCode = "997",
                CurrencyId = "USD"
            });
        }

        var translations = await context.CountryNames
            .Where(name => name.CountryId == countryId)
            .ToListAsync();
        context.CountryNames.RemoveRange(translations);
        await context.SaveChangesAsync();
    }

    [Given("country \"(.*)\" has the following translations:")]
    public async Task GivenCountryHasFollowingTranslations(string countryId, Table translations)
    {
        _expectedNames.Clear();
        foreach (var row in translations.Rows)
            _expectedNames.Add(new ExpectedCountryName(row["Language"], row["Name"], row["Nationality"]));

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var languageIds = _expectedNames.Select(name => name.LanguageId).ToArray();
        var existingNames = await context.CountryNames
            .Where(name => name.CountryId == countryId && languageIds.Contains(name.LanguageId))
            .ToListAsync();

        foreach (var expectedName in _expectedNames)
        {
            var existingName = existingNames.SingleOrDefault(name => name.LanguageId == expectedName.LanguageId);
            Assert.NotNull(existingName);
            existingName.Name = expectedName.Name;
            existingName.Nationality = expectedName.Nationality;
        }

        await context.SaveChangesAsync();
    }

    [When("the client requests all names for country \"(.*)\"")]
    public async Task WhenClientRequestsAllNamesForCountry(string countryId)
    {
        _response = await _fixture.Client.GetAsync($"/api/v1/Countries/{countryId}/names", TestAuthenticationMode.User);
    }

    [When("the client requests the name for country \"(.*)\" and language \"(.*)\"")]
    public async Task WhenClientRequestsCountryName(string countryId, string languageId)
    {
        _response = await _fixture.Client.GetAsync($"/api/v1/Countries/{countryId}/names/{languageId}", TestAuthenticationMode.User);
    }

    [Then("the response status is (.*)")]
    public async Task ThenResponseStatusIs(int expectedStatusCode)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync();
        Assert.True((int)_response.StatusCode == expectedStatusCode,
            $"Expected {(HttpStatusCode)expectedStatusCode} but received {(int)_response.StatusCode}: {responseBody}");
    }

    [Then("the response contains (.*) country names")]
    public async Task ThenResponseContainsCountryNames(int expectedCount)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        _names = JsonSerializer.Deserialize<List<CountryNameResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(expectedCount, _names!.Count);
    }

    [Then("each country name contains its language, name and nationality")]
    public async Task ThenEachCountryNameContainsLanguageNameAndNationality()
    {
        var returnedNames = _names!
            .Select(name => new ExpectedCountryName(name.LanguageId, name.Name, name.Nationality))
            .ToArray();

        foreach (var expectedName in _expectedNames)
            Assert.Contains(expectedName, returnedNames);
    }

    [Then("each country name contains its country and native language name")]
    public async Task ThenEachCountryNameContainsCountryAndNativeLanguageName()
    {
        Assert.Equal("US", _names!.Select(name => name.CountryId).Distinct().Single());
        Assert.Equal(new[] { "English", "Français", "العربية" },
            _names.Select(name => name.LanguageName).OrderBy(name => name, StringComparer.Ordinal).ToArray());
    }

    [Then("the service country name catalog contains all countries")]
    public async Task ThenServiceCountryNameCatalogContainsAllCountries()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/CountryNames", TestAuthenticationMode.Service);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var catalog = await response.Content.ReadFromJsonAsync<List<CountryNameResponse>>(JsonSerializerOptions.Web);
        Assert.NotNull(catalog);
        Assert.Equal(6, catalog.Count);
        Assert.Equal(3, catalog.Count(name => name.CountryId == "US"));
        Assert.Equal(3, catalog.Count(name => name.CountryId == "TN"));
    }

    [Then("the country name response contains country \"(.*)\", language \"(.*)\" and native language name \"(.*)\"")]
    public async Task ThenCountryNameResponseContainsCountryAndNativeLanguageName(string countryId, string languageId, string nativeName)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var countryName = JsonSerializer.Deserialize<CountryNameResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(countryId, countryName!.CountryId);
        Assert.Equal(languageId, countryName.LanguageId);
        Assert.Equal(nativeName, countryName.LanguageName);
    }

    [Then("the response contains the expected name \"(.*)\" and nationality \"(.*)\"")]
    public async Task ThenResponseContainsExpectedCountryName(string expectedName, string expectedNationality)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var countryName = JsonSerializer.Deserialize<CountryNameResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.Equal(expectedName, countryName!.Name);
        Assert.Equal(expectedNationality, countryName.Nationality);
    }
}
