using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypes.StepDefinitions;

public sealed partial class BankAccountTypeSteps
{
    [When(@"^the client updates the bank account type with natural person availability (true|false) and organisation availability (true|false)$")]
    public async Task Update(bool naturalPerson, bool organisation) =>
        _response = await Client.PutAsync(TypeUrl(_id),
            new { IsNaturalPersonBankAccountType = naturalPerson, IsOrganisationBankAccountType = organisation }, TestAuthenticationMode.User);

    [Then(@"^the bank account type is available for natural persons (true|false) and organisations (true|false)$")]
    public async Task Availability(bool naturalPerson, bool organisation)
    {
        var type = await Client.GetAsJsonAsync<TypeResponse>(TypeUrl(_id), TestAuthenticationMode.User);
        Assert.NotNull(type);
        Assert.Equal(_id, type.Id);
        Assert.Equal(naturalPerson, type.IsNaturalPersonBankAccountType);
        Assert.Equal(organisation, type.IsOrganisationBankAccountType);
    }
}

