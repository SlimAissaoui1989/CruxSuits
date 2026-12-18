using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.Persons.Address;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypes;

public sealed class AddressTypesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private const string AddressTypesUrl = "/api/v1/AddressTypes";
    private readonly PersonsIntegrationFixture _fixture = new();

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Create_ReturnsCreatedAndPersistsOwnerAvailability(bool naturalPerson, bool organisation)
    {
        var request = new AddressTypeRequest
        {
            IsNaturalPersonAddressType = naturalPerson,
            IsOrganisationAddressType = organisation
        };

        using var response = await _fixture.Client.PostAsync(AddressTypesUrl, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var type = await response.Content.ReadFromJsonAsync<AddressTypeResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(type);
        Assert.True(type.Id > 0);
        Assert.Equal(naturalPerson, type.IsNaturalPersonAddressType);
        Assert.Equal(organisation, type.IsOrganisationAddressType);
        Assert.Contains($"{AddressTypesUrl}/{type.Id}", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);

        var saved = await _fixture.Client.GetAsJsonAsync<AddressTypeResponse>($"{AddressTypesUrl}/{type.Id}", TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(type.Id, saved.Id);
        Assert.Equal(naturalPerson, saved.IsNaturalPersonAddressType);
        Assert.Equal(organisation, saved.IsOrganisationAddressType);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Update_ReturnsNoContentAndPersistsOwnerAvailability(bool naturalPerson, bool organisation)
    {
        var url = $"{AddressTypesUrl}/{_fixture.SharedAddressTypeId}";
        var request = new UpdateAddressTypeRequest
        {
            IsNaturalPersonAddressType = naturalPerson,
            IsOrganisationAddressType = organisation
        };

        using var response = await _fixture.Client.PutAsync(url, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        var saved = await _fixture.Client.GetAsJsonAsync<AddressTypeResponse>(url, TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(naturalPerson, saved.IsNaturalPersonAddressType);
        Assert.Equal(organisation, saved.IsOrganisationAddressType);
        Assert.Equal("Shared address", saved.Name);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndSoftDeletesAddressType()
    {
        var id = _fixture.SharedAddressTypeId;
        var url = $"{AddressTypesUrl}/{id}";
        using var response = await _fixture.Client.DeleteAsync(url, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var getResponse = await _fixture.Client.GetAsync(url, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var deleted = await context.AddressTypes.IgnoreQueryFilters().SingleAsync(type => type.Id == id, TestContext.Current.CancellationToken);
        Assert.True(deleted.IsDeleted);
    }

    [Fact]
    public async Task Remove_WhenTypeIsUsed_PreservesExistingAddressAndRejectsNewAddress()
    {
        var id = _fixture.NaturalPersonAddressTypeId;
        var addressesUrl = $"/api/v1/Persons/{PersonsIntegrationFixture.SeededNaturalPersonId}/Addresses";
        using var response = await _fixture.Client.DeleteAsync($"{AddressTypesUrl}/{id}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var address = await _fixture.Client.GetAsJsonAsync<AddressResponse>(
            $"{addressesUrl}/{_fixture.NaturalPersonAddressId}", TestAuthenticationMode.User);
        Assert.NotNull(address);
        Assert.Equal(id, address.AddressTypeId);

        using var createResponse = await _fixture.Client.PostAsync(addressesUrl, new AddressRequest
        {
            AddressString = "36 Market Street",
            PostalCode = "1000",
            LocalityId = "TN-TU-BRD",
            AddressTypeId = id
        }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, createResponse.StatusCode);
    }
}
