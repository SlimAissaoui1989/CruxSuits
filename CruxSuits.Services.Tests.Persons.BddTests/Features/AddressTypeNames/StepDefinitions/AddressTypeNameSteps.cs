using System.Net;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypeNames.StepDefinitions;

[Binding]
[Scope(Tag = "addressTypeNames")]
public sealed partial class AddressTypeNameSteps
{
    private PersonsBddFixture _fixture = null!;
    private HttpResponseMessage? _response;
    private readonly HashSet<int> _preparedTypes = [];
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private HttpClient Client => _fixture.Client;
    private CancellationToken CancellationToken => TestContext.Current.CancellationToken;

    [BeforeScenario("addressTypeNames")]
    public async Task StartApi()
    {
        _fixture = new PersonsBddFixture(seedAddressTypes: false);
        await _fixture.InitializeAsync(CancellationToken);
    }

    [AfterScenario("addressTypeNames")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"^the supported languages are ""en"", ""fr"" and ""ar""$")]
    public void GivenSupportedLanguages()
    {
        // PersonsBddApiFactory supplies the en, fr and ar language catalog.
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

    private async Task<T> ReadResponseAsync<T>()
    {
        Assert.NotNull(_response);
        var body = await _response.Content.ReadAsStringAsync(CancellationToken);
        var result = JsonSerializer.Deserialize<T>(body, JsonOptions);
        Assert.NotNull(result);
        return result;
    }

    private static string NamesUrl(int id) => $"/api/v1/AddressTypes/{id}/names";
    private static string NameUrl(int id, string language) => $"{NamesUrl(id)}/{language}";

    private async Task PrepareTypeAsync(int id)
    {
        if (!_preparedTypes.Add(id))
            return;

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var type = await context.AddressTypes.IgnoreQueryFilters().SingleOrDefaultAsync(value => value.Id == id, CancellationToken);
        if (type is null)
        {
            await context.Database.OpenConnectionAsync(CancellationToken);
            try
            {
                await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [AddressTypes] ON", CancellationToken);
                try
                {
                    context.AddressTypes.Add(new AddressType
                    {
                        Id = id,
                        IsNaturalPersonAddressType = true,
                        CreatedDate = DateTime.UtcNow
                    });
                    await context.SaveChangesAsync(CancellationToken);
                }
                finally
                {
                    await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [AddressTypes] OFF", CancellationToken);
                }
            }
            finally
            {
                await context.Database.CloseConnectionAsync();
            }
        }

        await context.Set<AddressTypeName>().Where(value => value.AddressTypeId == id).ExecuteDeleteAsync(CancellationToken);
    }

    private async Task SeedNameAsync(int id, string language, string name)
    {
        await PrepareTypeAsync(id);
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        context.Set<AddressTypeName>().Add(new AddressTypeName
        {
            AddressTypeId = id,
            LanguageId = language,
            Name = name
        });
        await context.SaveChangesAsync(CancellationToken);
    }

    private async Task<AddressTypeName?> FindNameAsync(int id, string language)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.Set<AddressTypeName>().AsNoTracking()
            .SingleOrDefaultAsync(value => value.AddressTypeId == id && value.LanguageId == language, CancellationToken);
    }

    private sealed record NameResponse(string LanguageId, string Name);
}
