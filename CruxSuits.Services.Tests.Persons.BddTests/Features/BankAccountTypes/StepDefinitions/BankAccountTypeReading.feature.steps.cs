using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypes.StepDefinitions;

public sealed partial class BankAccountTypeSteps
{
    [When("the client lists bank account types")]
    public async Task List() => _response = await Client.GetAsync(Url, TestAuthenticationMode.User);

    [When(@"^the client lists bank account types for (natural persons|organisations)$")]
    public async Task ListForOwner(string ownerType)
    {
        var owner = ownerType == "natural persons" ? "Persons" : "Organisations";
        _response = await Client.GetAsync($"{Url}?personBaseType={owner}", TestAuthenticationMode.User);
    }

    [When("the client requests the bank account type")]
    public async Task Read() => _response = await Client.GetAsync(TypeUrl(_id), TestAuthenticationMode.User);

    [Then(@"^the list contains only bank account types available for (natural persons|organisations)$")]
    public async Task Filtered(string ownerType)
    {
        var types = await ReadAsync<TypeResponse[]>();
        Assert.NotEmpty(types);
        Assert.All(types, type => Assert.True(ownerType == "natural persons"
            ? type.IsNaturalPersonBankAccountType : type.IsOrganisationBankAccountType));
    }

    [Then("the list includes the bank account type available to both")]
    public async Task IncludesShared() =>
        Assert.Contains(await ReadAsync<TypeResponse[]>(), type => _sharedIds.Contains(type.Id) &&
            type.IsNaturalPersonBankAccountType && type.IsOrganisationBankAccountType);

    [Then("the bank account type response is an empty JSON array")]
    public async Task Empty() => Assert.Empty(await ReadAsync<TypeResponse[]>());

    [Then("the deleted bank account type is absent from the response")]
    public async Task DeletedAbsent() => Assert.DoesNotContain(await ReadAsync<TypeResponse[]>(), type => type.Id == _id);

    [Then("the response identifies the requested bank account type")]
    public async Task Identifies() => Assert.Equal(_id, (await ReadAsync<TypeResponse>()).Id);
}

