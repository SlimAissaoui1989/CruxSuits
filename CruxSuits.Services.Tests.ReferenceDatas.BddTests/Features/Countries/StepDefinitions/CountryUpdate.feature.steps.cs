using Reqnroll;
using System.Text.Json;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.BddTests.Features.Countries.StepDefinitions;

public sealed partial class CountriesControllerSteps
{
    [When("the client updates country \"(.*)\" with phone code \"(.*)\"")]
    public Task WhenClientUpdatesCountry(string countryId, string phoneCode) =>
        SendAsync(HttpMethod.Put, $"/api/v1/Countries/{countryId}", new
        {
            Alpha3Code = countryId == "US" ? "USA" : "ZZZ",
            NumericCode = countryId == "US" ? "840" : "998",
            PhoneCode = phoneCode,
            CurrencyId = "USD"
        });

    [Then("the updated country \"(.*)\" has phone code \"(.*)\"")]
    public async Task ThenUpdatedCountryHasPhoneCode(string countryId, string phoneCode)
    {
        Assert.Empty(await _response!.Content.ReadAsStringAsync());
        using var response = await _fixture.Client.GetAsync($"/api/v1/Countries/{countryId}");
        response.EnsureSuccessStatusCode();
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(phoneCode, GetString(json.RootElement, "PhoneCode"));
    }
}
