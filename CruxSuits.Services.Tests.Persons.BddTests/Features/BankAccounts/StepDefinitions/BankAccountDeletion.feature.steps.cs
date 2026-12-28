using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccounts.StepDefinitions;

public sealed partial class BankAccountSteps
{
    [When(@"^the client deletes the requested bank account for the (person|organisation)$")]
    public async Task WhenDeletes(string ownerType) =>
        _response = await Client.DeleteAsync(AccountUrl(ownerType), TestAuthenticationMode.User);

    [Then("the bank account is no longer available for the requested owner")]
    public async Task ThenDeleted()
    {
        Assert.Null(await FindAccountAsync(_ownerId, _accountId));
        _response?.Dispose();
        _response = await Client.GetAsync(AccountUrl(_ownerType), TestAuthenticationMode.User);
        Assert.Equal(System.Net.HttpStatusCode.NotFound, _response.StatusCode);
    }
}
