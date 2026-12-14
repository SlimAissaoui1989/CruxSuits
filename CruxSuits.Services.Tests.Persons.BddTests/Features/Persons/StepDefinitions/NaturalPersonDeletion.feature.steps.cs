using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class NaturalPersonSteps
{
    [When("the client removes the existing person by ID")]
    public async Task WhenClientRemovesExistingPerson() =>
        _response = await Client.DeleteAsync(NaturalPersonUrl(_existingNaturalPersonId), TestAuthenticationMode.User);

    [When("the client removes a person with an unknown ID")]
    public async Task WhenClientRemovesUnknownPerson() =>
        _response = await Client.DeleteAsync(NaturalPersonUrl(_unknownNaturalPersonId), TestAuthenticationMode.User);
}
