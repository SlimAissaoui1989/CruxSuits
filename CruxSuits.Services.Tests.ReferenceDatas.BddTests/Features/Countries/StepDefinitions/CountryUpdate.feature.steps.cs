using Reqnroll;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.Country;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [When("the client updates country \"(.*)\" with phone code \"(.*)\"")]
    public async Task WhenClientUpdatesCountry(string countryId, string phoneCode)
    {
        _response = await _fixture.Client.PutAsync($"/api/v1/Countries/{countryId}", new
        {
            Alpha3Code = countryId == "US" ? "USA" : "ZZZ",
            NumericCode = countryId == "US" ? "840" : "998",
            PhoneCode = phoneCode,
            CurrencyId = "USD"
        },
            TestAuthenticationMode.User);
    }

    [Then("the updated country \"(.*)\" has phone code \"(.*)\"")]
    public async Task ThenUpdatedCountryHasPhoneCode(string countryId, string phoneCode)
    {
        Assert.Empty(await _response!.Content.ReadAsStringAsync());
        var country = await _fixture.Client.GetAsJsonAsync<CountryDetailsResponse>(
            $"/api/v1/Countries/{countryId}", TestAuthenticationMode.User);
        Assert.NotNull(country);
        Assert.Equal(phoneCode, country.PhoneCode);
    }
}
