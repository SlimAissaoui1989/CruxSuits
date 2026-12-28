using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypeNames.StepDefinitions;

public sealed partial class BankAccountTypeNameSteps
{
    [When(@"^the client deletes the translation for the bank account type and language ""([^""]+)""$")]
    public async Task WhenDeletes(string language)
    {
        _language = language;
        _response = await Client.DeleteAsync(NameUrl(_typeId, language), TestAuthenticationMode.User);
    }

    [Then("the translation no longer exists")]
    public async Task ThenDeleted() => Assert.Null(await FindNameAsync(_language));
}
