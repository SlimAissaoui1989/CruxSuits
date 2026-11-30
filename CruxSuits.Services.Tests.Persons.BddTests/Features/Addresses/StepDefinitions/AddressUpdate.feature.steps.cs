using System.Net.Http.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Addresses.StepDefinitions;

public sealed partial class AddressSteps
{
    [When(@"^the client updates the requested address for the (person|organisation) with valid data$")]
    public Task WhenUpdatingWithValidData(string ownerType) =>
        UpdateAddressAsync(ownerType, ValidData(ownerType) with { AddressString = "24 Main Street" });

    [When(@"^the client updates the requested address for the person with no street address$")]
    public Task WhenUpdatingWithoutStreetAddress() =>
        UpdateAddressAsync("person", ValidData("person") with { AddressString = null });

    [When(@"^the client updates the requested address for the person with an unknown address type$")]
    public Task WhenUpdatingWithUnknownAddressType() =>
        UpdateAddressAsync("person", ValidData("person") with { AddressTypeId = int.MaxValue });

    [When(@"^the client updates the requested address for the (person|organisation) with a type reserved for a (person|organisation)$")]
    public Task WhenUpdatingWithIncompatibleAddressType(string ownerType, string otherOwnerType) =>
        UpdateAddressAsync(ownerType, ValidData(otherOwnerType));

    [Then("the address reflects the requested changes")]
    public async Task ThenAddressReflectsRequestedChanges()
    {
        using var response = await Client.GetAsync(AddressUrl(_ownerType));
        response.EnsureSuccessStatusCode();
        var address = await response.Content.ReadFromJsonAsync<AddressData>();
        Assert.Equal(_data, address);
    }

    private async Task UpdateAddressAsync(string ownerType, AddressData data)
    {
        _data = data;
        _response = await Client.PutAsJsonAsync(
            AddressUrl(ownerType),
            data,
            new System.Text.Json.JsonSerializerOptions { PropertyNamingPolicy = null});
    }
}
