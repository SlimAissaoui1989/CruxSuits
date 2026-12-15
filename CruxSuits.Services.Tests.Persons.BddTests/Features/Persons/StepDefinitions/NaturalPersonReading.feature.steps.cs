using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class NaturalPersonSteps
{
    [Given("no people exist")]
    public async Task GivenNoPeopleExist()
    {
        using var response = await Client.GetAsync(PersonsUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var people = await response.Content.ReadFromJsonAsync<NaturalPersonResponse[]>(TestContext.Current.CancellationToken);
        Assert.Empty(people!);
    }

    [When("the client lists people")]
    public async Task WhenClientListsPeople() =>
        _response = await Client.GetAsync(PersonsUrl, TestAuthenticationMode.User);

    [When("the client requests the existing person by ID")]
    public async Task WhenClientRequestsExistingPerson() =>
        _response = await Client.GetAsync(NaturalPersonUrl(_existingNaturalPersonId), TestAuthenticationMode.User);

    [When("the client requests a person with an unknown ID")]
    public async Task WhenClientRequestsUnknownPerson() =>
        _response = await Client.GetAsync(NaturalPersonUrl(_unknownNaturalPersonId), TestAuthenticationMode.User);

    [Then("the person response includes the existing person")]
    public async Task ThenResponseIncludesExistingPerson()
    {
        var people = await _response!.Content.ReadFromJsonAsync<NaturalPersonResponse[]>(TestContext.Current.CancellationToken);
        Assert.Contains(people!, person => person.Id == _existingNaturalPersonId);
    }

    [Then("the person response is an empty JSON array")]
    public async Task ThenResponseIsEmptyJsonArray()
    {
        var people = await _response!.Content.ReadFromJsonAsync<NaturalPersonResponse[]>(TestContext.Current.CancellationToken);
        Assert.Empty(people!);
    }

    [Then(@"the person response identifies the existing person as ""([^""]+) ([^""]+)""")]
    public async Task ThenResponseIdentifiesExistingPerson(string firstName, string lastName)
    {
        var person = await _response!.Content.ReadFromJsonAsync<NaturalPersonResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(person);
        Assert.Equal(_existingNaturalPersonId, person.Id);
        Assert.Equal(firstName, person.FirstName);
        Assert.Equal(lastName, person.LastName);
    }
}
