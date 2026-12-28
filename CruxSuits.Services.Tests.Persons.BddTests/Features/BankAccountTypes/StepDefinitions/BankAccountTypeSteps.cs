using System.Net;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypes.StepDefinitions;

[Binding]
[Scope(Tag = "bankAccountTypes")]
public sealed partial class BankAccountTypeSteps
{
    private const string Url = "/api/v1/BankAccountTypes";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private int _id = int.MaxValue;
    private object _request = new { };
    private readonly List<int> _sharedIds = [];
    private HttpClient Client => _fixture.Client;
    private static string TypeUrl(int id) => $"{Url}/{id}";

    [BeforeScenario("bankAccountTypes")]
    public async Task StartApi(ScenarioContext context)
    {
        _ownsFixture = !context.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal);
        if (_ownsFixture)
        {
            _fixture = new PersonsBddFixture(seedAddressTypes: false);
            await _fixture.InitializeAsync(TestContext.Current.CancellationToken);
        }
        else
            _fixture = await PersonsBddFixture.GetSharedAsync();
    }

    [AfterScenario("bankAccountTypes")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given("a bank account type exists")]
    public async Task GivenExists() => _id = await SeedAsync(true, false);

    [Given("a deleted bank account type exists")]
    public async Task GivenDeleted() => _id = await SeedAsync(true, false, deleted: true);

    [Given("no bank account type exists with the requested ID")]
    public void GivenUnknown() => _id = int.MaxValue;

    [Given("bank account types are available for natural persons, organisations, and both")]
    public async Task GivenOwnerTypes()
    {
        await SeedAsync(true, false);
        await SeedAsync(false, true);
        _sharedIds.Add(await SeedAsync(true, true));
    }

    [Given("no bank account types exist")]
    public async Task GivenEmpty()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        Assert.False(await context.Set<BankAccountType>().AnyAsync(TestContext.Current.CancellationToken));
    }

    [Then("the bank account type response status is (.*)")]
    public async Task Status(int status)
    {
        Assert.NotNull(_response);
        var body = await _response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private async Task<T> ReadAsync<T>()
    {
        Assert.NotNull(_response);
        var body = await _response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var value = JsonSerializer.Deserialize<T>(body, JsonOptions);
        Assert.NotNull(value);
        return value!;
    }

    private async Task<int> SeedAsync(bool naturalPerson, bool organisation, bool deleted = false)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var type = new BankAccountType
        {
            IsNaturalPersonBankAccountType = naturalPerson,
            IsOrganisationBankAccountType = organisation,
            IsDeleted = deleted,
            CreatedDate = DateTime.UtcNow
        };
        context.Add(type);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return type.Id;
    }

    private sealed record TypeResponse(int Id, bool IsNaturalPersonBankAccountType, bool IsOrganisationBankAccountType);
}

