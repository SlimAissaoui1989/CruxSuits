using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

public sealed partial class OrganisationSteps
{
    [When("the client removes the existing organisation by ID")]
    public async Task WhenClientRemovesExistingOrganisation() =>
        _response = await Client.DeleteAsync(OrganisationUrl(_existingOrganisationId), TestAuthenticationMode.User);

    [When("the client removes an organisation with an unknown ID")]
    public async Task WhenClientRemovesUnknownOrganisation() =>
        _response = await Client.DeleteAsync(OrganisationUrl(_unknownOrganisationId), TestAuthenticationMode.User);
}
