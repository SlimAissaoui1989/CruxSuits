using System.Net;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.Persons.BankAccount;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccounts;

public sealed class BankAccountsWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task CreateAndUpdate_ReturnBadRequestForInvalidTypeOrFields(bool organisation)
    {
        var request = BankAccountTestData.CreateRequest(fixture, organisation);
        var invalidRequests = new[]
        {
            request with { BankAccountTypeId = 0 },
            request with { BankAccountTypeId = int.MaxValue },
            request with { BankAccountTypeId = fixture.DeletedBankAccountTypeId },
            request with { BankAccountTypeId = BankAccountTestData.TypeId(fixture, !organisation) },
            request with { Iban = "" },
            request with { Iban = "   " },
            request with { Iban = new string('a', 21) },
            request with { BankName = "" },
            request with { BankName = "   " },
            request with { BankName = new string('a', 51) }
        };

        foreach (var invalid in invalidRequests)
        {
            using var create = await fixture.Client.PostAsync(BankAccountTestData.CollectionUrl(organisation), invalid, TestAuthenticationMode.User);
            using var update = await fixture.Client.PutAsync(BankAccountTestData.ItemUrl(fixture, organisation), invalid, TestAuthenticationMode.User);
            Assert.Equal(HttpStatusCode.BadRequest, create.StatusCode);
            Assert.Equal(HttpStatusCode.BadRequest, update.StatusCode);
        }

        await AssertSeedUnchangedAsync(organisation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsNotFoundForUnknownOwner(bool organisation)
    {
        using var response = await fixture.Client.PostAsync(BankAccountTestData.CollectionUrl(organisation, Guid.Empty),
            BankAccountTestData.CreateRequest(fixture, organisation), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        await AssertSeedUnchangedAsync(organisation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateAndRemove_ReturnNotFoundForUnknownOrUnownedAccount(bool organisation)
    {
        var id = BankAccountTestData.AccountId(fixture, organisation);
        var urls = new[]
        {
            $"{BankAccountTestData.CollectionUrl(organisation)}/{int.MaxValue}",
            $"{BankAccountTestData.CollectionUrl(organisation, Guid.Empty)}/{id}",
            $"{BankAccountTestData.CollectionUrl(organisation, BankAccountTestData.EmptyOwnerId(organisation))}/{id}",
            $"{BankAccountTestData.CollectionUrl(organisation)}/{BankAccountTestData.AccountId(fixture, !organisation)}"
        };
        var request = BankAccountTestData.UpdateRequest(fixture);
        foreach (var url in urls)
        {
            using var update = await fixture.Client.PutAsync(url, request, TestAuthenticationMode.User);
            using var remove = await fixture.Client.DeleteAsync(url, TestAuthenticationMode.User);
            Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
            Assert.Equal(HttpStatusCode.NotFound, remove.StatusCode);
        }

        await AssertSeedUnchangedAsync(organisation);
        await AssertSeedUnchangedAsync(!organisation);
    }

    private async Task AssertSeedUnchangedAsync(bool organisation)
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var ownerId = BankAccountTestData.OwnerId(organisation);
        var accounts = await context.BankAccounts.AsNoTracking()
            .Where(account => account.PersonBaseId == ownerId)
            .ToListAsync(TestContext.Current.CancellationToken);
        Assert.Equal(2, accounts.Count);
        var primary = Assert.Single(accounts, account => account.Id == BankAccountTestData.AccountId(fixture, organisation));
        Assert.Equal(organisation ? "TEST-ORG-0001" : "TEST-NAT-0001", primary.Iban);
        Assert.Equal(organisation ? "Business Bank" : "Personal Bank", primary.BankName);
        Assert.Equal(BankAccountTestData.TypeId(fixture, organisation), primary.BankAccountTypeId);
        Assert.Equal(1, primary.CountryId);
        var second = Assert.Single(accounts, account => account.Id == BankAccountTestData.SecondAccountId(fixture, organisation));
        Assert.Equal(organisation ? "TEST-ORG-0002" : "TEST-NAT-0002", second.Iban);
    }
}
