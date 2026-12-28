using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.BankAccount;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccounts;

public sealed class BankAccountsReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsOnlyAccountsOwnedByRequestedOwner(bool organisation)
    {
        using var response = await fixture.Client.GetAsync(BankAccountTestData.CollectionUrl(organisation), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var accounts = await response.Content.ReadFromJsonAsync<BankAccountResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(accounts);
        Assert.Equal(2, accounts.Length);
        var primary = Assert.Single(accounts, account => account.Id == BankAccountTestData.AccountId(fixture, organisation));
        Assert.Equal(organisation ? "TEST-ORG-0001" : "TEST-NAT-0001", primary.Iban);
        Assert.Equal(organisation ? "Business Bank" : "Personal Bank", primary.BankName);
        Assert.Equal(BankAccountTestData.TypeId(fixture, organisation), primary.BankAccountTypeId);
        Assert.Equal(1, primary.CountryId);
        var second = Assert.Single(accounts, account => account.Id == BankAccountTestData.SecondAccountId(fixture, organisation));
        Assert.Equal(organisation ? "TEST-ORG-0002" : "TEST-NAT-0002", second.Iban);
        Assert.Equal(fixture.SharedBankAccountTypeId, second.BankAccountTypeId);
        Assert.Equal(2, second.CountryId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsEmptyListForOwnerWithoutAccounts(bool organisation)
    {
        using var response = await fixture.Client.GetAsync(
            BankAccountTestData.CollectionUrl(organisation, BankAccountTestData.EmptyOwnerId(organisation)), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var accounts = await response.Content.ReadFromJsonAsync<BankAccountResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(accounts);
        Assert.Empty(accounts);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsNotFoundForUnknownOwner(bool organisation)
    {
        using var response = await fixture.Client.GetAsync(BankAccountTestData.CollectionUrl(organisation, Guid.Empty), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsOwnedAccount(bool organisation)
    {
        using var response = await fixture.Client.GetAsync(BankAccountTestData.ItemUrl(fixture, organisation), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var account = await response.Content.ReadFromJsonAsync<BankAccountResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(account);
        Assert.Equal(BankAccountTestData.AccountId(fixture, organisation), account.Id);
        Assert.Equal(organisation ? "TEST-ORG-0001" : "TEST-NAT-0001", account.Iban);
        Assert.Equal(organisation ? "Business Bank" : "Personal Bank", account.BankName);
        Assert.Equal(BankAccountTestData.TypeId(fixture, organisation), account.BankAccountTypeId);
        Assert.Equal(1, account.CountryId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetById_ReturnsNotFoundForUnknownOrUnownedAccount(bool organisation)
    {
        var id = BankAccountTestData.AccountId(fixture, organisation);
        var url = BankAccountTestData.CollectionUrl(organisation);
        using var unknown = await fixture.Client.GetAsync($"{url}/{int.MaxValue}", TestAuthenticationMode.User);
        using var sameKind = await fixture.Client.GetAsync(
            $"{BankAccountTestData.CollectionUrl(organisation, BankAccountTestData.EmptyOwnerId(organisation))}/{id}", TestAuthenticationMode.User);
        using var otherKind = await fixture.Client.GetAsync($"{url}/{BankAccountTestData.AccountId(fixture, !organisation)}", TestAuthenticationMode.User);
        using var unknownOwner = await fixture.Client.GetAsync(
            $"{BankAccountTestData.CollectionUrl(organisation, Guid.Empty)}/{id}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, sameKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherKind.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownOwner.StatusCode);
    }
}
