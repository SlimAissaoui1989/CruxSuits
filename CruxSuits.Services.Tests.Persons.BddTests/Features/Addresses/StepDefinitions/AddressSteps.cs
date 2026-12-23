using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.Extensions.DependencyInjection;
using Reqnroll;
using Xunit;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.Persons.Tests.BddTests.Features.Addresses.StepDefinitions;

[Binding]
[Scope(Tag = "addresses")]
public sealed partial class AddressSteps
{
    private PersonsBddFixture _fixture = null!;
    private bool _ownsFixture;
    private HttpResponseMessage? _response;
    private readonly Guid _unknownOwnerId = Guid.NewGuid();
    private Guid _ownerId;

    private int _addressId = int.MaxValue;
    private string _ownerType = "person";
    private AddressData _data = null!;
    private HttpClient Client => _fixture.Client;

    public AddressSteps() => _ownerId = _unknownOwnerId;

    [BeforeScenario("addresses")]
    public async Task StartApi(ScenarioContext scenarioContext)
    {
        _ownsFixture = !scenarioContext.ScenarioInfo.Tags.Contains("shared_db", StringComparer.Ordinal);
        if (_ownsFixture)
        {
            _fixture = new PersonsBddFixture();
            await _fixture.InitializeAsync(TestContext.Current.CancellationToken);
        }
        else
            _fixture = await PersonsBddFixture.GetSharedAsync();
        _data = ValidData("person");
    }

    [AfterScenario("addresses")]
    public async Task StopApi()
    {
        _response?.Dispose();
        if (_ownsFixture && _fixture is not null)
            await _fixture.DisposeAsync();
    }

    [Given(@"^no (person|organisation) exists with the requested ID$")]
    public void GivenUnknownOwner(string ownerType) => _ownerType = ownerType;

    [Given(@"^the requested (person|organisation) exists$")]
    public async Task GivenOwnerExists(string ownerType)
    {
        _ownerType = ownerType;
        (_ownerId, _) = await SeedOwnerAsync(ownerType, withAddress: false);
    }

    [Given(@"^the requested (person|organisation) owns the address$")]
    public async Task GivenOwnerOwnsAddress(string ownerType)
    {
        _ownerType = ownerType;
        (_ownerId, _addressId) = await SeedOwnerAsync(ownerType, withAddress: true);
    }

    [Given(@"^the requested address belongs to a different (person|organisation)$")]
    public async Task GivenAddressBelongsToDifferentOwner(string otherOwnerType) =>
        (_, _addressId) = await SeedOwnerAsync(otherOwnerType, withAddress: true);

    [Given("no address exists with the requested ID")]
    public async Task GivenUnknownAddress()
    {
        if (_ownerId == _unknownOwnerId)
            await GivenOwnerExists(_ownerType);

        _addressId = int.MaxValue;
    }

    [Then(@"^the address response status is (\d+)$")]
    public async Task ThenAddressStatusIs(int status)
    {
        var body = await _response!.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(status == (int)_response.StatusCode, body);
        if (status == (int)HttpStatusCode.NoContent)
            Assert.Empty(body);
    }

    private async Task<(Guid OwnerId, int AddressId)> SeedOwnerAsync(string ownerType, bool withAddress)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        PersonBase owner = ownerType == "person"
            ? new NaturalPerson { FirstName = "Alice", LastName = "Martin" }
            : new Organisation { OrganisationTypeId = 1 };
        owner.Id = Guid.NewGuid();
        owner.DisplayName = "Address scenario owner";
        var data = ValidData(ownerType);
        Address? address = withAddress ? new Address
        {
            AddressString = data.AddressString!,
            PostalCode = data.PostalCode,
            LocalityId = data.LocalityId,
            AddressTypeId = data.AddressTypeId,
            PersonBase = owner
        } : null;

        context.Add(owner);
        if (address is not null)
            context.Add(address);

        await context.SaveChangesAsync();
        return (owner.Id, address?.Id ?? int.MaxValue);
    }

    private string AddressesUrl(string ownerType) =>
        $"/api/v1/{(ownerType == "person" ? "Persons" : "Organisations")}/{_ownerId}/Addresses";

    private string AddressUrl(string ownerType) => $"{AddressesUrl(ownerType)}/{_addressId}";

    private AddressData ValidData(string ownerType) =>
        new("12 Main Street", "1000", "TN-TU-BRD",
            ownerType == "person" ? _ownsFixture ? 1 : 4 : _ownsFixture ? 2 : 1);

    private sealed record AddressData(string? AddressString, string PostalCode, string LocalityId, int AddressTypeId);
}
