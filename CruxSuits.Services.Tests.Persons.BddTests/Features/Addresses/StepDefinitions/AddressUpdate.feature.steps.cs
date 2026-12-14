using CruxSuits.Shared.DTOs.Persons.Address;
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
        var address = await Client.GetAsJsonAsync<AddressResponse>(AddressUrl(_ownerType), TestAuthenticationMode.User);
        Assert.NotNull(address);
        Assert.Equal(_data.AddressString, address.AddressString);
        Assert.Equal(_data.PostalCode, address.PostalCode);
        Assert.Equal(_data.LocalityId, address.LocalityId);
        Assert.Equal(_data.AddressTypeId, address.AddressTypeId);
    }

    private async Task UpdateAddressAsync(string ownerType, AddressData data)
    {
        _data = data;
        _response = await Client.PutAsync(
            AddressUrl(ownerType),
            new AddressRequest
            {
                AddressString = data.AddressString!,
                PostalCode = data.PostalCode,
                LocalityId = data.LocalityId,
                AddressTypeId = data.AddressTypeId
            },
            TestAuthenticationMode.User);
    }
}
