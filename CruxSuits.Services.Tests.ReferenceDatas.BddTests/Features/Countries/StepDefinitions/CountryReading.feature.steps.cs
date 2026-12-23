using System.Text.Json;
using System.Net;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [Given("a test country \"(.*)\" has only an English name \"(.*)\"")]
    public async Task GivenTestCountryHasOnlyAnEnglishName(string countryId, string name)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        if (!_ownsFixture)
        {
            var country = await context.Countries.SingleAsync(item => item.Id == countryId);
            var countryName = await context.CountryNames.SingleAsync(item => item.CountryId == countryId && item.LanguageId == "en");
            Assert.Equal("QXZ", country.Alpha3Code);
            Assert.Equal("997", country.NumericCode);
            Assert.Equal("+999", country.PhoneCode);
            Assert.Equal(name, countryName.Name);
            Assert.Equal("Testlander", countryName.Nationality);
            return;
        }
        context.Countries.Add(new Country
        {
            Id = countryId,
            Alpha3Code = "QXZ",
            NumericCode = "997",
            PhoneCode = "+999",
            CurrencyId = "USD",
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        });
        context.CountryNames.Add(new CountryName
        {
            CountryId = countryId,
            LanguageId = "en",
            Name = name,
            Nationality = "Testlander"
        });
        await context.SaveChangesAsync();
    }

    [When("the client lists countries in language \"(.*)\"")]
    public Task WhenClientListsCountries(string languageId) =>
        SendAsync(HttpMethod.Get, "/api/v1/Countries", acceptLanguage: languageId);

    [When("the client lists phone-code options in language \"(.*)\"")]
    public Task WhenClientListsPhoneCodeOptions(string languageId) =>
        SendAsync(HttpMethod.Get, "/api/v1/Countries/phone-code-options", acceptLanguage: languageId);

    [When("the client requests country \"(.*)\"")]
    public Task WhenClientRequestsCountry(string countryId) =>
        SendAsync(HttpMethod.Get, $"/api/v1/Countries/{countryId}");

    [Then("the country API response status is (.*)")]
    public async Task ThenCountryApiResponseStatusIs(int statusCode)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync();
        Assert.True((int)_response.StatusCode == statusCode,
            $"Expected {(HttpStatusCode)statusCode} but received {(int)_response.StatusCode}: {responseBody}");
    }

    [Then("the country list contains country \"(.*)\" named \"(.*)\" with alpha-3 code \"(.*)\" and numeric code \"(.*)\"")]
    public async Task ThenCountryListContainsCountry(string countryId, string name, string alpha3Code, string numericCode)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var countries = JsonSerializer.Deserialize<List<CountryResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(countries);
        var country = Assert.Single(countries, item => item.Id == countryId);

        Assert.Equal(name, country.Name);
        Assert.Equal(alpha3Code, country.Alpha3Code);
        Assert.Equal(numericCode, country.NumericCode);
    }

    [Then("the phone-code options contain country \"(.*)\" named \"(.*)\" with phone code \"(.*)\"")]
    public async Task ThenPhoneCodeOptionsContainCountry(string countryId, string name, string phoneCode)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var countries = JsonSerializer.Deserialize<List<CountryPhoneCodeResponse>>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(countries);
        var country = Assert.Single(countries, item => item.Id == countryId);

        Assert.Equal(name, country.Name);
        Assert.Equal(phoneCode, country.PhoneCode);
    }

    [Then("the country details contain id \"(.*)\", alpha-3 code \"(.*)\", numeric code \"(.*)\" and currency \"(.*)\"")]
    public async Task ThenCountryDetailsContainExpectedFields(string countryId, string alpha3Code, string numericCode, string currencyId)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var country = JsonSerializer.Deserialize<CountryDetailsResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(country);
        Assert.Equal(countryId, country.Id);
        Assert.Equal(alpha3Code, country.Alpha3Code);
        Assert.Equal(numericCode, country.NumericCode);
        Assert.Equal(currencyId, country.CurrencyId);
    }
}
