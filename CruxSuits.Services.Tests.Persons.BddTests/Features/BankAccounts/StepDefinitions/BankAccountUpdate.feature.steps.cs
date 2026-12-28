using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccounts.StepDefinitions;

public sealed partial class BankAccountSteps
{
    [When(@"^the client updates the requested bank account for the (person|organisation) with valid data$")]
    public async Task WhenUpdates(string ownerType)
    {
        _data = await ValidDataAsync(updated: true);
        await UpdateAsync(ownerType);
    }

    [When(@"^the client updates the requested bank account for the (person|organisation) with an unknown bank account type$")]
    public async Task WhenUpdatesUnknownType(string ownerType)
    {
        _data = (await ValidDataAsync(updated: true)) with { BankAccountTypeId = int.MaxValue };
        await UpdateAsync(ownerType);
    }

    [When(@"^the client updates the requested bank account for the (person|organisation) with a type reserved for a (person|organisation)$")]
    public async Task WhenUpdatesIneligibleType(string ownerType, string otherOwnerType)
    {
        _data = (await ValidDataAsync(updated: true)) with
        {
            BankAccountTypeId = await SeedTypeAsync(otherOwnerType == "person", otherOwnerType == "organisation")
        };
        await UpdateAsync(ownerType);
    }

    private async Task UpdateAsync(string ownerType) =>
        _response = await Client.PutAsync(AccountUrl(ownerType), _data, TestAuthenticationMode.User);

    [Then("the bank account reflects the requested changes")]
    public async Task ThenUpdated()
    {
        var stored = await FindAccountAsync(_ownerId, _accountId);
        Assert.NotNull(stored);
        AssertData(_data, StoredData(stored));
        _response?.Dispose();
        _response = await Client.GetAsync(AccountUrl(_ownerType), TestAuthenticationMode.User);
        Assert.True(_response.IsSuccessStatusCode);
        AssertData(_data, (await ReadResponseAsync()).Data);
    }

    [Then("the bank account remains unchanged")]
    [Then("the other owner's bank account remains unchanged")]
    public async Task ThenUnchanged()
    {
        Assert.NotNull(_original);
        var stored = await FindAccountAsync(_accountOwnerId, _accountId);
        Assert.NotNull(stored);
        AssertData(_original, StoredData(stored));
    }
}
