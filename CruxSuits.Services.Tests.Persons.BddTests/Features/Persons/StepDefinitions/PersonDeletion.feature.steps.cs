using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class PersonSteps
{
    [When("the client removes the existing person by ID")]
    public async Task WhenClientRemovesExistingPerson() =>
        _response = await _client.DeleteAsync(PersonUrl(_existingPersonId));

    [When("the client removes a person with an unknown ID")]
    public async Task WhenClientRemovesUnknownPerson() =>
        _response = await _client.DeleteAsync(PersonUrl(_unknownPersonId));
}
