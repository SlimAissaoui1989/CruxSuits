using System.Net.Http.Json;
using System.Text.Json;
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
        using var response = await _client.GetAsync(OrganisationUrl(_existingOrganisationId));
        Assert.Equal(System.Net.HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(displayName, json.RootElement.GetProperty("DisplayName").GetString());
    }

    private async Task UpdateOrganisationAsync(Guid id, string displayName) =>
        _response = await _client.PutAsJsonAsync(OrganisationUrl(id), new
        {
            DisplayName = displayName,
            AlternateName = "Northwind",
            OrganisationTypeId = 1
        }, ApiJsonOptions);
}
