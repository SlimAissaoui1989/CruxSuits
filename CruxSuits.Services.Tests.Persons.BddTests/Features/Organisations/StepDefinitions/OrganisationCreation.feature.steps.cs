using CruxSuits.Shared.DTOs.Persons.Organisation;
using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

public sealed partial class OrganisationSteps
{
    [When(@"the client creates an organisation named ""([^""]+)"" with alternate name ""([^""]+)""")]
    public async Task WhenClientCreatesOrganisation(string displayName, string alternateName) =>
        _response = await CreateOrganisationAsync(displayName, alternateName);

    [When("the client creates an organisation without a display name")]
    public async Task WhenClientCreatesOrganisationWithoutDisplayName() =>
        _response = await Client.PostAsync(
            OrganisationsUrl,
            new OrganisationRequest { DisplayName = string.Empty, AlternateName = "Northwind", OrganisationTypeId = 1 },
            TestAuthenticationMode.User);
}
