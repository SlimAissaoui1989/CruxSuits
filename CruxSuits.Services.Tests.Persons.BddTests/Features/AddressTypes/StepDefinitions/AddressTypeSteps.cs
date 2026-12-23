using System.Net;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.AddressTypes.StepDefinitions;

[Binding]
[Scope(Tag = "addressTypes")]
public sealed partial class AddressTypeSteps
{
    private const string AddressTypesUrl = "/api/v1/AddressTypes";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpClient Client => _fixture.Client;
    private HttpResponseMessage? _response;
    private int _addressTypeId = int.MaxValue;
    private AddressTypeRequest _request = new();

    [BeforeScenario("addressTypes")]
    public async Task StartApi(ScenarioContext scenarioContext)
    {
        _ownsFixture = !scenarioContext.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal);
        if (_ownsFixture)
        {
            _fixture = new PersonsBddFixture(seedAddressTypes: false);
            await _fixture.InitializeAsync(TestContext.Current.CancellationToken);
        }
        else
            _fixture = await PersonsBddFixture.GetSharedAsync();
    }

    [AfterScenario("addressTypes")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given("an address type exists")]
    public async Task GivenAddressTypeExists() =>
        _addressTypeId = await SeedAddressTypeAsync(true, false, "Existing address");

    [Given("a deleted address type exists")]
    public async Task GivenDeletedAddressTypeExists() =>
        _addressTypeId = await SeedAddressTypeAsync(true, false, "Deleted address", isDeleted: true);

    [Given("no address type exists with the requested ID")]
    public void GivenUnknownAddressType() => _addressTypeId = int.MaxValue;

    [Given("no address types exist")]
    public async Task GivenNoAddressTypesExist()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        Assert.False(await context.AddressTypes.AnyAsync(TestContext.Current.CancellationToken));
    }

    [Then("the address type response status is (.*)")]
    public async Task ThenAddressTypeResponseStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private async Task<T> ReadResponseAsync<T>()
    {
        var body = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        var result = JsonSerializer.Deserialize<T>(body, JsonOptions);
        Assert.NotNull(result);
        return result!;
    }

    private async Task<int> SeedAddressTypeAsync(bool naturalPerson, bool organisation, string englishName,
        string? frenchName = null, string? arabicName = null, bool isDeleted = false)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var names = new List<AddressTypeName>
        {
            new() { LanguageId = "en", Name = englishName }
        };
        if (frenchName is not null)
            names.Add(new AddressTypeName { LanguageId = "fr", Name = frenchName });
        if (arabicName is not null)
            names.Add(new AddressTypeName { LanguageId = "ar", Name = arabicName });

        var type = new AddressType
        {
            IsNaturalPersonAddressType = naturalPerson,
            IsOrganisationAddressType = organisation,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = isDeleted,
            Names = names
        };

        context.Add(type);
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
        return type.Id;
    }

    private static string AddressTypeUrl(int id) => $"{AddressTypesUrl}/{id}";
}
