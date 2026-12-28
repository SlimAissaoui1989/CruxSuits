using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.Persons.BankAccount;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccounts;

public sealed class BankAccountsIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly PersonsIntegrationFixture _fixture = new();

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsCreatedAndPersistsAccountForOwner(bool organisation)
    {
        var url = BankAccountTestData.CollectionUrl(organisation);
        var request = BankAccountTestData.CreateRequest(_fixture, organisation) with { BankName = new string('a', 50) };
        using var response = await _fixture.Client.PostAsync(url, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<BankAccountResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.True(created.Id > 0);
        Assert.Equal(request.Iban, created.Iban);
        Assert.Equal(request.BankName, created.BankName);
        Assert.Equal(request.CountryId, created.CountryId);
        Assert.Equal(request.BankAccountTypeId, created.BankAccountTypeId);
        Assert.Contains($"{url}/{created.Id}", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);

        var saved = await _fixture.Client.GetAsJsonAsync<BankAccountResponse>($"{url}/{created.Id}", TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(created.Id, saved.Id);
        Assert.Equal(request.Iban, saved.Iban);
        Assert.Equal(request.BankName, saved.BankName);
        Assert.Equal(request.CountryId, saved.CountryId);
        Assert.Equal(request.BankAccountTypeId, saved.BankAccountTypeId);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var persisted = await context.BankAccounts.AsNoTracking().SingleAsync(account => account.Id == created.Id, TestContext.Current.CancellationToken);
        Assert.Equal(BankAccountTestData.OwnerId(organisation), persisted.PersonBaseId);
        Assert.Equal(request.Iban, persisted.Iban);
        Assert.Equal(request.BankName, persisted.BankName);
        Assert.Equal(request.CountryId, persisted.CountryId);
        Assert.Equal(request.BankAccountTypeId, persisted.BankAccountTypeId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_ReturnsNoContentAndPreservesOwnerAndOtherAccount(bool organisation)
    {
        var url = BankAccountTestData.ItemUrl(_fixture, organisation);
        var request = BankAccountTestData.UpdateRequest(_fixture);
        using var response = await _fixture.Client.PutAsync(url, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var saved = await _fixture.Client.GetAsJsonAsync<BankAccountResponse>(url, TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(BankAccountTestData.AccountId(_fixture, organisation), saved.Id);
        Assert.Equal(request.Iban, saved.Iban);
        Assert.Equal(request.BankName, saved.BankName);
        Assert.Equal(request.CountryId, saved.CountryId);
        Assert.Equal(request.BankAccountTypeId, saved.BankAccountTypeId);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var id = BankAccountTestData.AccountId(_fixture, organisation);
        var persisted = await context.BankAccounts.AsNoTracking().SingleAsync(account => account.Id == id, TestContext.Current.CancellationToken);
        Assert.Equal(BankAccountTestData.OwnerId(organisation), persisted.PersonBaseId);
        Assert.Equal(request.Iban, persisted.Iban);
        Assert.Equal(request.BankName, persisted.BankName);
        Assert.Equal(request.CountryId, persisted.CountryId);
        Assert.Equal(request.BankAccountTypeId, persisted.BankAccountTypeId);
        await AssertOtherAccountUnchangedAsync(context, organisation);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Remove_ReturnsNoContentAndDeletesOnlyRequestedAccount(bool organisation)
    {
        var url = BankAccountTestData.ItemUrl(_fixture, organisation);
        using var response = await _fixture.Client.DeleteAsync(url, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        using var missing = await _fixture.Client.GetAsync(url, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var id = BankAccountTestData.AccountId(_fixture, organisation);
        Assert.False(await context.BankAccounts.AnyAsync(account => account.Id == id, TestContext.Current.CancellationToken));
        await AssertOtherAccountUnchangedAsync(context, organisation);
        await AssertOtherAccountUnchangedAsync(context, !organisation);
    }

    private async Task AssertOtherAccountUnchangedAsync(PersonContext context, bool organisation)
    {
        var id = BankAccountTestData.SecondAccountId(_fixture, organisation);
        var account = await context.BankAccounts.AsNoTracking().SingleAsync(value => value.Id == id, TestContext.Current.CancellationToken);
        Assert.Equal(BankAccountTestData.OwnerId(organisation), account.PersonBaseId);
        Assert.Equal(organisation ? "TEST-ORG-0002" : "TEST-NAT-0002", account.Iban);
        Assert.Equal("Shared Bank", account.BankName);
        Assert.Equal(2, account.CountryId);
        Assert.Equal(_fixture.SharedBankAccountTypeId, account.BankAccountTypeId);
    }
}
