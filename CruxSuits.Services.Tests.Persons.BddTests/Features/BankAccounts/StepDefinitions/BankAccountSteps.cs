using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccounts.StepDefinitions;

[Binding]
[Scope(Tag = "bankAccounts")]
public sealed partial class BankAccountSteps
{
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private readonly Guid _unknownOwnerId = Guid.NewGuid();
    private Guid _ownerId;
    private Guid _accountOwnerId;
    private int _accountId = int.MaxValue;
    private string _ownerType = "person";
    private BankAccountData _data = null!;
    private BankAccountData? _original;
    private HttpClient Client => _fixture.Client;
    private CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [BeforeScenario("bankAccounts")]
    public async Task StartApi(ScenarioContext context)
    {
        var title = context.ScenarioInfo.Title;
        _ownsFixture = title != "Return not found when listing bank accounts for an unknown owner"
            && title != "Return an empty list when an owner has no bank accounts";
        if (_ownsFixture)
        {
            _fixture = new PersonsBddFixture(seedAddressTypes: false);
            await _fixture.InitializeAsync(CancellationToken);
        }
        else
            _fixture = await PersonsBddFixture.GetSharedAsync();
        _ownerId = _unknownOwnerId;
    }

    [AfterScenario("bankAccounts")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"^no (person|organisation) exists with the requested ID$")]
    public void GivenUnknownOwner(string ownerType)
    {
        _ownerType = ownerType;
        _ownerId = _unknownOwnerId;
    }

    [Given(@"^the requested (person|organisation) exists$")]
    public async Task GivenOwnerExists(string ownerType)
    {
        _ownerType = ownerType;
        _ownerId = await SeedOwnerAsync(ownerType);
    }

    [Given(@"^the requested (person|organisation) owns the bank account$")]
    public async Task GivenOwnerOwnsAccount(string ownerType)
    {
        await GivenOwnerExists(ownerType);
        await SeedRequestedAccountAsync(_ownerId);
    }

    [Given(@"^the requested bank account belongs to a different (person|organisation)$")]
    public async Task GivenDifferentOwner(string ownerType)
    {
        var otherOwnerId = await SeedOwnerAsync(ownerType);
        await SeedRequestedAccountAsync(otherOwnerId);
    }

    [Given("no bank account exists with the requested ID")]
    public void GivenUnknownAccount() => _accountId = int.MaxValue;

    [Then(@"^the bank account response status is (\d+)$")]
    public async Task ThenStatus(int status)
    {
        Assert.NotNull(_response);
        var body = await _response.Content.ReadAsStringAsync(CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private string AccountsUrl(string ownerType) =>
        $"/api/v1/{(ownerType == "person" ? "Persons" : "Organisations")}/{_ownerId}/BankAccounts";

    private string AccountUrl(string ownerType) => $"{AccountsUrl(ownerType)}/{_accountId}";

    private async Task<Guid> SeedOwnerAsync(string ownerType)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        PersonBase owner = ownerType == "person"
            ? new NaturalPerson { FirstName = "Alice", LastName = "Martin" }
            : new Organisation { OrganisationTypeId = 1 };
        owner.Id = Guid.NewGuid();
        owner.DisplayName = "Bank account scenario owner";
        context.Add(owner);
        await context.SaveChangesAsync(CancellationToken);
        return owner.Id;
    }

    private async Task<BankAccountData> ValidDataAsync(bool updated = false)
    {
        var typeId = await SeedTypeAsync(true, true);
        return updated
            ? new BankAccountData("FR761234567890123456", "Updated bank", 2, typeId)
            : new BankAccountData("TN591000603518359847", "Original bank", 1, typeId);
    }

    private async Task<int> SeedTypeAsync(bool naturalPerson, bool organisation)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var type = new BankAccountType
        {
            IsNaturalPersonBankAccountType = naturalPerson,
            IsOrganisationBankAccountType = organisation,
            CreatedDate = DateTime.UtcNow
        };
        context.Add(type);
        await context.SaveChangesAsync(CancellationToken);
        return type.Id;
    }

    private async Task SeedRequestedAccountAsync(Guid ownerId)
    {
        var data = await ValidDataAsync();
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var account = new BankAccount
        {
            PersonBaseId = ownerId,
            Iban = data.Iban,
            BankName = data.BankName,
            CountryId = data.CountryId,
            BankAccountTypeId = data.BankAccountTypeId
        };
        context.Add(account);
        await context.SaveChangesAsync(CancellationToken);
        _accountOwnerId = ownerId;
        _accountId = account.Id;
        _original = data;
        _data = data;
    }

    private async Task<BankAccount?> FindAccountAsync(Guid ownerId, int id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.Set<BankAccount>().AsNoTracking()
            .SingleOrDefaultAsync(account => account.PersonBaseId == ownerId && account.Id == id, CancellationToken);
    }

    private static void AssertData(BankAccountData expected, BankAccountData actual)
    {
        Assert.Equal(expected.Iban, actual.Iban);
        Assert.Equal(expected.BankName, actual.BankName);
        Assert.Equal(expected.CountryId, actual.CountryId);
        Assert.Equal(expected.BankAccountTypeId, actual.BankAccountTypeId);
    }

    private static BankAccountData StoredData(BankAccount account) =>
        new(account.Iban, account.BankName, account.CountryId, account.BankAccountTypeId);

    private async Task<BankAccountResponse> ReadResponseAsync()
    {
        Assert.NotNull(_response);
        var response = await _response.Content.ReadAsStringAsync(CancellationToken);
        BankAccountResponse? bankAccountResponse = JsonSerializer.Deserialize<BankAccountResponse>(response);
        Assert.NotNull(bankAccountResponse);
        return bankAccountResponse;
    }

    private sealed record BankAccountData(string Iban, string BankName, int CountryId, int? BankAccountTypeId);
    private sealed record BankAccountResponse(int Id, string Iban, string BankName, int CountryId, int? BankAccountTypeId)
    {
        public BankAccountData Data => new(Iban, BankName, CountryId, BankAccountTypeId);
    }
}
