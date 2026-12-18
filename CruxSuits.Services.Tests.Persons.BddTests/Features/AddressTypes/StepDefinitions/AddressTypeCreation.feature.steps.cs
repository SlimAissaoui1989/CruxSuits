using CruxSuits.Shared.DTOs.Persons.AddressType;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypes.StepDefinitions;

public sealed partial class AddressTypeSteps
{
    [Given(@"^(?:valid )?address type data with natural person availability (true|false) and organisation availability (true|false)$")]
    public void GivenAddressTypeData(bool naturalPerson, bool organisation) =>
        _request = new AddressTypeRequest
        {
            IsNaturalPersonAddressType = naturalPerson,
            IsOrganisationAddressType = organisation
        };

    [When("the client creates the address type")]
    public async Task WhenClientCreatesAddressType() =>
        _response = await Client.PostAsync(AddressTypesUrl, _request, TestAuthenticationMode.User);

    [Then("the created address type has a generated ID")]
    public async Task ThenCreatedTypeHasGeneratedId()
    {
        var type = await ReadResponseAsync<AddressTypeResponse>();
        Assert.True(type.Id > 0);
        _addressTypeId = type.Id;
    }
}
