using CruxSuits.Shared.DTOs.Persons.AddressType;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypes.StepDefinitions;

public sealed partial class AddressTypeSteps
{
    [When(@"^the client updates the address type with natural person availability (true|false) and organisation availability (true|false)$")]
    public async Task WhenClientUpdatesAddressType(bool naturalPerson, bool organisation) =>
        _response = await Client.PutAsync(AddressTypeUrl(_addressTypeId), new UpdateAddressTypeRequest
        {
            IsNaturalPersonAddressType = naturalPerson,
            IsOrganisationAddressType = organisation
        }, TestAuthenticationMode.User);

    [Then(@"^the address type is available for natural persons (true|false) and organisations (true|false)$")]
    public async Task ThenTypeHasRequestedAvailability(bool naturalPerson, bool organisation)
    {
        var type = await Client.GetAsJsonAsync<AddressTypeResponse>(AddressTypeUrl(_addressTypeId), TestAuthenticationMode.User);
        Assert.NotNull(type);
        Assert.Equal(_addressTypeId, type.Id);
        Assert.Equal(naturalPerson, type.IsNaturalPersonAddressType);
        Assert.Equal(organisation, type.IsOrganisationAddressType);
    }
}
