using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

public sealed partial class OrganisationSteps
{
    [When(@"the client updates the existing organisation name to ""([^""]+)""")]
    public Task WhenClientUpdatesExistingOrganisation(string displayName) =>
        UpdateOrganisationAsync(_existingOrganisationId, displayName);

    [When("the client updates the existing organisation without a display name")]
    public Task WhenClientUpdatesOrganisationWithoutDisplayName() =>
        UpdateOrganisationAsync(_existingOrganisationId, string.Empty);

    [When("the client updates an organisation with an unknown ID using valid data")]
    public Task WhenClientUpdatesUnknownOrganisation() =>
        UpdateOrganisationAsync(_unknownOrganisationId, "Northwind International");

    [Then(@"the existing organisation has the name ""([^""]+)""")]
    public async Task ThenExistingOrganisationHasName(string displayName)
    {
        using var response = await Client.GetAsync(OrganisationUrl(_existingOrganisationId), TestAuthenticationMode.User);
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        var organisation = await response.Content.ReadFromJsonAsync<OrganisationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisation);
        Assert.Equal(displayName, organisation.DisplayName);
    }

    private async Task UpdateOrganisationAsync(Guid id, string displayName) =>
        _response = await Client.PutAsync(
            OrganisationUrl(id),
            new UpdateOrganisationRequest
            {
                DisplayName = displayName,
                AlternateName = "Northwind",
                OrganisationTypeId = 1
            },
            TestAuthenticationMode.User);
}
