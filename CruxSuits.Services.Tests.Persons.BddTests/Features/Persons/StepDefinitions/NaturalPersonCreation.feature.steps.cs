using System.Net.Http.Json;
using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class NaturalPersonSteps
{
    [When(@"the client creates a person with first name ""([^""]*)"" and last name ""([^""]*)""")]
    public async Task WhenClientCreatesPerson(string firstName, string lastName) =>
        _response = await _client.PostAsJsonAsync(
            PersonsUrl, new { FirstName = firstName, LastName = lastName }, ApiJsonOptions);
}
