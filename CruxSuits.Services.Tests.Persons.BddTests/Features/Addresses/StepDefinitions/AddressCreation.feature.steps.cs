using CruxSuits.Shared.DTOs.Persons.Address;
using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Addresses.StepDefinitions;

public sealed partial class AddressSteps
{
    [Given(@"^an existing (person|organisation) and valid address data for that owner type$")]
    public async Task GivenOwnerAndValidData(string ownerType)
    {
        await GivenOwnerExists(ownerType);
        _data = ValidData(ownerType);
    }

    [Given("an existing person and address data without a street address")]
    public async Task GivenMissingStreetAddress()
    {
        await GivenOwnerAndValidData("person");
        _data = _data with { AddressString = null };
    }

    [Given("an existing person and address data with an unknown address type")]
    public async Task GivenUnknownAddressType()
    {
        await GivenOwnerAndValidData("person");
        _data = _data with { AddressTypeId = int.MaxValue };
    }

    [Given(@"^an existing (person|organisation) and address data with a type reserved for a (person|organisation)$")]
    public async Task GivenIncompatibleAddressType(string ownerType, string otherOwnerType)
    {
        await GivenOwnerExists(ownerType);
        _data = ValidData(otherOwnerType);
    }

    [Given("the address data is valid for the requested owner type")]
    public void GivenValidAddressData() => _data = ValidData(_ownerType);

    [When(@"^the client creates the address for the (person|organisation)$")]
    public async Task WhenCreatingAddress(string ownerType) =>
        _response = await Client.PostAsync(
            AddressesUrl(ownerType),
            new AddressRequest
            {
                AddressString = _data.AddressString!,
                PostalCode = _data.PostalCode,
                LocalityId = _data.LocalityId,
                AddressTypeId = _data.AddressTypeId
            },
            TestAuthenticationMode.User);
}
