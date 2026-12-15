using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Reqnroll;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Persons.StepDefinitions;

public sealed partial class NaturalPersonSteps
{
    [When(@"the client creates a person with first name ""([^""]*)"" and last name ""([^""]*)""")]
    public async Task WhenClientCreatesPerson(string firstName, string lastName) =>
        _response = await Client.PostAsync(
            PersonsUrl,
            new NaturalPersonRequest { FirstName = firstName, LastName = lastName },
            TestAuthenticationMode.User);
}
