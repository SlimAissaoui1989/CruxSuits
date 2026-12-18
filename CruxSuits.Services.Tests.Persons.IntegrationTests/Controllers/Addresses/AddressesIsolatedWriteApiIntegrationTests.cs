using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Addresses;

public sealed class AddressesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly PersonsIntegrationFixture _fixture = new();

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Create_ReturnsCreatedAndPersistsAddress(bool organisation)
    {
        var url = AddressTestData.CollectionUrl(organisation);
        var request = AddressTestData.CreateRequest(_fixture, organisation);
        using var response = await _fixture.Client.PostAsync(url, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var address = await response.Content.ReadFromJsonAsync<AddressResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(address);
        Assert.True(address.Id > 0);
        Assert.Equal("Le Bardo", address.LocalityName);
        Assert.True(response.Headers.Location is not null);
        Assert.Contains($"{url}/{address.Id}", response.Headers.Location.ToString(), StringComparison.OrdinalIgnoreCase);

        var saved = await _fixture.Client.GetAsJsonAsync<AddressResponse>($"{url}/{address.Id}", TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(request.AddressString, saved.AddressString);
        Assert.Equal(request.PostalCode, saved.PostalCode);
        Assert.Equal(request.LocalityId, saved.LocalityId);
        Assert.Equal(request.AddressTypeId, saved.AddressTypeId);
        Assert.Equal(request.Note, saved.Note);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var persisted = await context.Addresses.SingleAsync(value => value.Id == address.Id, TestContext.Current.CancellationToken);
        Assert.Equal(organisation ? PersonsIntegrationFixture.SeededOrganisationId : PersonsIntegrationFixture.SeededNaturalPersonId, persisted.PersonBaseId);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Update_ReturnsNoContentAndPersistsAddressChanges(bool organisation)
    {
        var url = AddressTestData.ItemUrl(_fixture, organisation);
        var request = AddressTestData.UpdateRequest(_fixture, organisation);
        using var response = await _fixture.Client.PutAsync(url, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        var saved = await _fixture.Client.GetAsJsonAsync<AddressResponse>(url, TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(request.AddressString, saved.AddressString);
        Assert.Equal(request.PostalCode, saved.PostalCode);
        Assert.Equal(request.LocalityId, saved.LocalityId);
        Assert.Equal(request.AddressTypeId, saved.AddressTypeId);
        Assert.Equal(request.Note, saved.Note);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task Remove_ReturnsNoContentAndDeletesOnlyRequestedAddress(bool organisation)
    {
        var url = AddressTestData.ItemUrl(_fixture, organisation);
        using var response = await _fixture.Client.DeleteAsync(url, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var removed = await _fixture.Client.GetAsync(url, TestAuthenticationMode.User);
        using var other = await _fixture.Client.GetAsync(AddressTestData.ItemUrl(_fixture, !organisation), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, removed.StatusCode);
        Assert.Equal(HttpStatusCode.OK, other.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var id = AddressTestData.AddressId(_fixture, organisation);
        Assert.False(await context.Addresses.AnyAsync(address => address.Id == id, TestContext.Current.CancellationToken));
    }
}
