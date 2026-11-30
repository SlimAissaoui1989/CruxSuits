using System.Text.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

public sealed partial class OrganisationSteps
{
    [When("the client lists organisations")]
    public async Task WhenClientListsOrganisations() =>
        _response = await _client.GetAsync(OrganisationsUrl);

    [When("the client requests the existing organisation by ID")]
    public async Task WhenClientRequestsExistingOrganisation() =>
        _response = await _client.GetAsync(OrganisationUrl(_existingOrganisationId));

    [When("the client requests an organisation with an unknown ID")]
    public async Task WhenClientRequestsUnknownOrganisation() =>
        _response = await _client.GetAsync(OrganisationUrl(_unknownOrganisationId));

    [Then("the organisation response includes the existing organisation")]
    public async Task ThenResponseIncludesExistingOrganisation()
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Contains(json.RootElement.EnumerateArray(),
            organisation => organisation.GetProperty("Id").GetGuid() == _existingOrganisationId);
    }

    [Then("the organisation response is an empty JSON array")]
    public async Task ThenResponseIsEmptyJsonArray()
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }

    [Then(@"the organisation response identifies the existing organisation as ""([^""]+)""")]
    public async Task ThenResponseIdentifiesExistingOrganisation(string displayName)
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(_existingOrganisationId, json.RootElement.GetProperty("Id").GetGuid());
        Assert.Equal(displayName, json.RootElement.GetProperty("DisplayName").GetString());
    }
}
