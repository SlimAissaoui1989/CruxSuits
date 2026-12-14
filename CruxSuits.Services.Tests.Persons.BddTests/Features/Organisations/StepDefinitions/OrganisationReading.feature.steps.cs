using System.Text.Json;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Organisations.StepDefinitions;

public sealed partial class OrganisationSteps
{
    [When("the client lists organisations")]
    public async Task WhenClientListsOrganisations() =>
        _response = await Client.GetAsync(OrganisationsUrl, TestAuthenticationMode.User);

    [When("the client requests the existing organisation by ID")]
    public async Task WhenClientRequestsExistingOrganisation() =>
        _response = await Client.GetAsync(OrganisationUrl(_existingOrganisationId), TestAuthenticationMode.User);

    [When("the client requests an organisation with an unknown ID")]
    public async Task WhenClientRequestsUnknownOrganisation() =>
        _response = await Client.GetAsync(OrganisationUrl(_unknownOrganisationId), TestAuthenticationMode.User);

    [Then("the organisation response includes the existing organisation")]
    public async Task ThenResponseIncludesExistingOrganisation()
    {
        var organisations = await _response!.Content.ReadFromJsonAsync<OrganisationResponse[]>(TestContext.Current.CancellationToken);
        Assert.Contains(organisations!, organisation => organisation.Id == _existingOrganisationId);
    }

    [Then("the organisation response is an empty JSON array")]
    public async Task ThenResponseIsEmptyJsonArray()
    {
        var organisations = await _response!.Content.ReadFromJsonAsync<OrganisationResponse[]>(TestContext.Current.CancellationToken);
        Assert.Empty(organisations!);
    }

    [Then(@"the organisation response identifies the existing organisation as ""([^""]+)""")]
    public async Task ThenResponseIdentifiesExistingOrganisation(string displayName)
    {
        var organisation = await _response!.Content.ReadFromJsonAsync<OrganisationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisation);
        Assert.Equal(_existingOrganisationId, organisation.Id);
        Assert.Equal(displayName, organisation.DisplayName);
    }
}
