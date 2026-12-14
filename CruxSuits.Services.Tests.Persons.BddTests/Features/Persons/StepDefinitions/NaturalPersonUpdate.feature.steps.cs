using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class NaturalPersonSteps
{
    [When(@"the client updates the existing person's first name to ""([^""]*)"" and last name to ""([^""]*)""")]
    public Task WhenClientUpdatesExistingPerson(string firstName, string lastName) =>
        UpdatePersonAsync(_existingNaturalPersonId, firstName, lastName);

    [When("the client updates the existing person with an invalid payload")]
    public Task WhenClientUpdatesPersonWithInvalidPayload() =>
        UpdatePersonAsync(_existingNaturalPersonId, string.Empty, "Martin");

    [When("the client updates a person with an unknown ID using valid data")]
    public Task WhenClientUpdatesUnknownPerson() =>
        UpdatePersonAsync(_unknownNaturalPersonId, "Emma", "Bernard");

    private async Task UpdatePersonAsync(Guid id, string firstName, string lastName) =>
        _response = await Client.PutAsync(
            NaturalPersonUrl(id),
            new UpdateNaturalPersonRequest { FirstName = firstName, LastName = lastName },
            TestAuthenticationMode.User);
}
