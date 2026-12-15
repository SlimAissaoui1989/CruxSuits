using System.Text.Json;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [When("the client creates country \"(.*)\" with alpha-3 code \"(.*)\", numeric code \"(.*)\", phone code \"(.*)\" and currency \"(.*)\"")]
    public async Task WhenClientCreatesCountry(string countryId, string alpha3Code, string numericCode, string phoneCode, string currencyId)
    {
        _response = await _fixture.Client.PostAsync("/api/v1/Countries", new
        {
            Id = countryId,
            Alpha3Code = alpha3Code,
            NumericCode = numericCode,
            PhoneCode = phoneCode,
            CurrencyId = currencyId
        },
            TestAuthenticationMode.User);
    }

    [Then("the created country can be retrieved with alpha-3 code \"(.*)\" and numeric code \"(.*)\"")]
    public async Task ThenCreatedCountryCanBeRetrieved(string alpha3Code, string numericCode)
    {
        var responseBody = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var createdCountry = JsonSerializer.Deserialize<CountryResponse>(responseBody, JsonSerializerOptions.Web);
        Assert.NotNull(createdCountry);

        var country = await _fixture.Client.GetAsJsonAsync<CountryDetailsResponse>(
            $"/api/v1/Countries/{createdCountry.Id}", TestAuthenticationMode.User);
        Assert.NotNull(country);
        Assert.Equal(alpha3Code, country.Alpha3Code);
        Assert.Equal(numericCode, country.NumericCode);
    }
}
