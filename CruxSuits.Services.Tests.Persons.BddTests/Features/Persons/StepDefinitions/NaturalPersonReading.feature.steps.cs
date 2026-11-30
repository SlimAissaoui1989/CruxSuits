using System.Net;
using System.Text.Json;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class NaturalPersonSteps
{
    [Given("no people exist")]
    public async Task GivenNoPeopleExist()
    {
        using var response = await _client.GetAsync(PersonsUrl);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }

    [When("the client lists people")]
    public async Task WhenClientListsPeople() =>
        _response = await _client.GetAsync(PersonsUrl);

    [When("the client requests the existing person by ID")]
    public async Task WhenClientRequestsExistingPerson() =>
        _response = await _client.GetAsync(NaturalPersonUrl(_existingNaturalPersonId));

    [When("the client requests a person with an unknown ID")]
    public async Task WhenClientRequestsUnknownPerson() =>
        _response = await _client.GetAsync(NaturalPersonUrl(_unknownNaturalPersonId));

    [Then("the person response includes the existing person")]
    public async Task ThenResponseIncludesExistingPerson()
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Contains(json.RootElement.EnumerateArray(),
            person => person.GetProperty("Id").GetGuid() == _existingNaturalPersonId);
    }

    [Then("the person response is an empty JSON array")]
    public async Task ThenResponseIsEmptyJsonArray()
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(0, json.RootElement.GetArrayLength());
    }

    [Then(@"the person response identifies the existing person as ""([^""]+) ([^""]+)""")]
    public async Task ThenResponseIdentifiesExistingPerson(string firstName, string lastName)
    {
        using var json = JsonDocument.Parse(await _response!.Content.ReadAsStringAsync());
        Assert.Equal(_existingNaturalPersonId, json.RootElement.GetProperty("Id").GetGuid());
        Assert.Equal(firstName, json.RootElement.GetProperty("FirstName").GetString());
        Assert.Equal(lastName, json.RootElement.GetProperty("LastName").GetString());
    }
}
