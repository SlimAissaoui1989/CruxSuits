using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccounts.StepDefinitions;

public sealed partial class BankAccountSteps
{
    [Given(@"^an existing (person|organisation) and valid bank account data for that owner type$")]
    public async Task GivenValidData(string ownerType)
    {
        await GivenOwnerExists(ownerType);
        _data = await ValidDataAsync();
    }

    [Given(@"^an existing (person|organisation) and bank account data with an unknown bank account type$")]
    public async Task GivenUnknownType(string ownerType)
    {
        await GivenValidData(ownerType);
        _data = _data with { BankAccountTypeId = int.MaxValue };
    }

    [Given(@"^an existing (person|organisation) and bank account data with a type reserved for a (person|organisation)$")]
    public async Task GivenIneligibleType(string ownerType, string otherOwnerType)
    {
        await GivenValidData(ownerType);
        _data = _data with { BankAccountTypeId = await SeedTypeAsync(otherOwnerType == "person", otherOwnerType == "organisation") };
    }

    [Given("the bank account data is valid for the requested owner type")]
    public async Task GivenValidRequestedData() => _data = await ValidDataAsync();

    [When(@"^the client creates the bank account for the (person|organisation)$")]
    public async Task WhenCreates(string ownerType) =>
        _response = await Client.PostAsync(AccountsUrl(ownerType), _data, TestAuthenticationMode.User);

    [Then("the bank account is stored for the requested owner")]
    public async Task ThenStoredForOwner()
    {
        var response = await ReadResponseAsync();
        Assert.True(response.Id > 0);
        _accountId = response.Id;
        var account = await FindAccountAsync(_ownerId, _accountId);
        Assert.NotNull(account);
        Assert.Equal(_ownerId, account.PersonBaseId);
        AssertData(_data, StoredData(account));
    }

    [Then("the stored bank account matches the requested data")]
    public async Task ThenStoredMatches()
    {
        var account = await FindAccountAsync(_ownerId, _accountId);
        Assert.NotNull(account);
        AssertData(_data, StoredData(account));
        AssertData(_data, (await ReadResponseAsync()).Data);
    }

    [Then("no bank account is stored for the request")]
    public async Task ThenNothingStored()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        Assert.False(await context.Set<BankAccount>().AnyAsync(account => account.PersonBaseId == _ownerId, CancellationToken));
    }
}
