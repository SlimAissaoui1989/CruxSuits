using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypes.StepDefinitions;

public sealed partial class BankAccountTypeSteps
{
    [Given(@"^(?:valid )?bank account type data with natural person availability (true|false) and organisation availability (true|false)$")]
    public void GivenData(bool naturalPerson, bool organisation) =>
        _request = new { IsNaturalPersonBankAccountType = naturalPerson, IsOrganisationBankAccountType = organisation };

    [When("the client creates the bank account type")]
    public async Task Create() => _response = await Client.PostAsync(Url, _request, TestAuthenticationMode.User);

    [Then("the created bank account type has a generated ID")]
    public async Task CreatedId()
    {
        var type = await ReadAsync<TypeResponse>();
        Assert.True(type.Id > 0);
        _id = type.Id;
    }
}

