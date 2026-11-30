using System.Text.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Addresses.StepDefinitions;

public sealed partial class AddressSteps
{
    [Given("a person with addresses exists")]
    [Given("a person has an address")]
    public Task GivenPersonWithAddress() => GivenOwnerOwnsAddress("person");

    [Given("an organisation with addresses exists")]
    [Given("an organisation has an address")]
    public Task GivenOrganisationWithAddress() => GivenOwnerOwnsAddress("organisation");

    [Given(@"^(?:a|an) (person|organisation) does not own the requested address$")]
    public async Task GivenUnownedAddress(string ownerType)
    {
        await GivenOwnerExists(ownerType);
        await GivenAddressBelongsToDifferentOwner(ownerType);
    }

    [Given("the requested person or organisation exists without addresses")]
    public Task GivenOwnerWithoutAddresses() => GivenOwnerExists("person");

    [When(@"^the client lists addresses for that (person|organisation|person or organisation)$")]
    public async Task WhenListingAddresses(string ownerType) =>
        _response = await Client.GetAsync(AddressesUrl(ownerType == "person or organisation" ? _ownerType : ownerType));

    [When("the client lists addresses using an unsupported person base type")]
    public async Task WhenListingUnsupportedType()
    {
        await GivenOwnerExists("person");
        _response = await Client.GetAsync($"/api/v1/Unsupported/{_ownerId}/Addresses");
    }

    [When(@"^the client reads that address for the (person|organisation)$")]
    public async Task WhenReadingAddress(string ownerType) =>
        _response = await Client.GetAsync(AddressUrl(ownerType));

    [When("the client reads that address")]
    public Task WhenReadingRequestedAddress() => WhenReadingAddress(_ownerType);

    [Then("the address response is an empty JSON array")]
    public async Task ThenAddressResponseIsEmpty()
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }
}
