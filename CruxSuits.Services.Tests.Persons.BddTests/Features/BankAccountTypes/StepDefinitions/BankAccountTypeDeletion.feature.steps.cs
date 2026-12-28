using System.Net;
using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypes.StepDefinitions;

public sealed partial class BankAccountTypeSteps
{
    [When("the client deletes the bank account type")]
    public async Task Delete() => _response = await Client.DeleteAsync(TypeUrl(_id), TestAuthenticationMode.User);

    [Then("the bank account type is no longer available for reading")]
    public async Task NoLongerReadable()
    {
        using var response = await Client.GetAsync(TypeUrl(_id), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}

