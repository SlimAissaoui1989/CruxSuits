using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Addresses.StepDefinitions;

public sealed partial class AddressSteps
{
    [When(@"^the client deletes the requested address for the (person|organisation)$")]
    public async Task WhenDeletingAddress(string ownerType) =>
        _response = await Client.DeleteAsync(AddressUrl(ownerType), TestAuthenticationMode.User);
}
