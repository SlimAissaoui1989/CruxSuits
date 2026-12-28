using System.Net.Http.Json;
using CruxSuits.Tests.Shared;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccounts.StepDefinitions;

public sealed partial class BankAccountSteps
{
    private readonly Dictionary<int, BankAccountData> _expectedAccounts = [];

    [Given(@"^an existing (person|organisation) with bank accounts$")]
    public async Task GivenOwnerWithAccounts(string ownerType)
    {
        await GivenOwnerExists(ownerType);
        await SeedRequestedAccountAsync(_ownerId);
        _expectedAccounts.Add(_accountId, _data);
    }

    [Given(@"^an existing (person|organisation) without bank accounts$")]
    public Task GivenOwnerWithoutAccounts(string ownerType)
    {
        _ownerType = ownerType;
        _ownerId = ownerType == "person" ? _fixture.SecondaryNaturalPersonId : _fixture.SecondaryOrganisationId;
        return Task.CompletedTask;
    }

    [When(@"^the client lists bank accounts for the (person|organisation)$")]
    public async Task WhenLists(string ownerType) =>
        _response = await Client.GetAsync(AccountsUrl(ownerType), TestAuthenticationMode.User);

    [When(@"^the client reads the requested bank account for the (person|organisation)$")]
    public async Task WhenReads(string ownerType) =>
        _response = await Client.GetAsync(AccountUrl(ownerType), TestAuthenticationMode.User);

    [Then("the response contains the requested owner's bank accounts")]
    public async Task ThenListMatches()
    {
        Assert.NotNull(_response);
        var accounts = await _response.Content.ReadFromJsonAsync<BankAccountResponse[]>(CancellationToken);
        Assert.NotNull(accounts);
        Assert.Equal(_expectedAccounts.Count, accounts.Length);
        foreach (var expected in _expectedAccounts)
            AssertData(expected.Value, Assert.Single(accounts, account => account.Id == expected.Key).Data);
    }

    [Then("the bank account response is an empty JSON array")]
    public async Task ThenEmpty()
    {
        Assert.NotNull(_response);
        var accounts = await _response.Content.ReadFromJsonAsync<BankAccountResponse[]>(CancellationToken);
        Assert.NotNull(accounts);
        Assert.Empty(accounts);
    }

    [Then("the response contains the requested bank account data")]
    public async Task ThenReadMatches()
    {
        var account = await ReadResponseAsync();
        Assert.Equal(_accountId, account.Id);
        AssertData(_data, account.Data);
    }
}
