using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

public sealed partial class OrganisationSteps
{
    [When("the client removes the existing organisation by ID")]
    public async Task WhenClientRemovesExistingOrganisation() =>
        _response = await _client.DeleteAsync(OrganisationUrl(_existingOrganisationId));

    [When("the client removes an organisation with an unknown ID")]
    public async Task WhenClientRemovesUnknownOrganisation() =>
        _response = await _client.DeleteAsync(OrganisationUrl(_unknownOrganisationId));
}
