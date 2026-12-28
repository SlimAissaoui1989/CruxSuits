using System.Net;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.BankAccountTypeNames.StepDefinitions;

[Binding]
[Scope(Tag = "bankAccountTypeNames")]
public sealed partial class BankAccountTypeNameSteps
{
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private int _typeId;
    private string _language = "";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private CancellationToken CancellationToken => TestContext.Current.CancellationToken;
    private HttpClient Client => _fixture.Client;

    [BeforeScenario("bankAccountTypeNames")]
    public async Task StartApi(ScenarioContext context)
    {
        _ownsFixture = context.ScenarioInfo.Title != "Return not found when the bank account type does not exist";
        if (_ownsFixture)
        {
            _fixture = new PersonsBddFixture(seedAddressTypes: false);
            await _fixture.InitializeAsync(CancellationToken);
        }
        else
            _fixture = await PersonsBddFixture.GetSharedAsync();
    }

    [AfterScenario("bankAccountTypeNames")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"^the supported languages are ""en"", ""fr"" and ""ar""$")]
    public void GivenSupportedLanguages()
    {
        // The Persons BDD language catalog supplies en, fr and ar.
    }

    [Then(@"^the response status is (\d+)$")]
    public async Task ThenResponseStatusIs(int status)
    {
        Assert.NotNull(_response);
        var body = await _response.Content.ReadAsStringAsync(CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private static string NamesUrl(int id) => $"/api/v1/BankAccountTypes/{id}/names";
    private static string NameUrl(int id, string language) => $"{NamesUrl(id)}/{language}";

    private async Task<T> ReadResponseAsync<T>()
    {
        Assert.NotNull(_response);
        var body = await _response.Content.ReadAsStringAsync(CancellationToken);
        var result = JsonSerializer.Deserialize<T>(body, JsonOptions);
        Assert.NotNull(result);
        return result;
    }

    private async Task<int> CreateTypeAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var type = new BankAccountType
        {
            IsNaturalPersonBankAccountType = true,
            CreatedDate = DateTime.UtcNow
        };
        context.Add(type);
        await context.SaveChangesAsync(CancellationToken);
        return type.Id;
    }

    private async Task SeedNameAsync(string language, string name)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        context.Set<BankAccountTypeName>().Add(new BankAccountTypeName
        {
            BankAccountTypeId = _typeId,
            LanguageId = language,
            Name = name
        });
        await context.SaveChangesAsync(CancellationToken);
    }

    private async Task<BankAccountTypeName?> FindNameAsync(string language)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.Set<BankAccountTypeName>().AsNoTracking()
            .SingleOrDefaultAsync(value => value.BankAccountTypeId == _typeId && value.LanguageId == language, CancellationToken);
    }

    private sealed record NameResponse(int BankAccountTypeId, string LanguageId, string Name);
}
