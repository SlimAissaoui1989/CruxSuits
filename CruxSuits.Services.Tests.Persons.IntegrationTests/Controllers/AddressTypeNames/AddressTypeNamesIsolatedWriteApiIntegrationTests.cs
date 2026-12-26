using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.AddressTypeNames;

public sealed class AddressTypeNamesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly PersonsIntegrationFixture _fixture = new();
    private static string NamesUrl(int id) => $"/api/v1/AddressTypes/{id}/names";

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));
    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Theory]
    [InlineData(TestAuthenticationMode.User)]
    [InlineData(TestAuthenticationMode.Service)]
    public async Task Create_ReturnsCreatedAndPersistsTranslation(TestAuthenticationMode mode)
    {
        var id = _fixture.SharedAddressTypeId;
        var request = new AddressTypeNameRequest { LanguageId = "fr", Name = "Adresse partagée" };

        using var response = await _fixture.Client.PostAsync(NamesUrl(id), request, mode);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<AddressTypeNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal(id, created.AddressTypeId);
        Assert.Equal(request.LanguageId, created.LanguageId);
        Assert.Equal(request.Name, created.Name);
        var url = $"{NamesUrl(id)}/fr";
        Assert.Contains(url, response.Headers.Location?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        var saved = await _fixture.Client.GetAsJsonAsync<AddressTypeNameResponse>(url, TestAuthenticationMode.User);
        Assert.Equal(created, saved);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndChangesOnlyName()
    {
        var url = $"{NamesUrl(_fixture.NaturalPersonAddressTypeId)}/fr";
        using var response = await _fixture.Client.PutAsync(url,
            new UpdateAddressTypeNameRequest { Name = "Adresse personnelle" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var saved = await _fixture.Client.GetAsJsonAsync<AddressTypeNameResponse>(url, TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(_fixture.NaturalPersonAddressTypeId, saved.AddressTypeId);
        Assert.Equal("fr", saved.LanguageId);
        Assert.Equal("Adresse personnelle", saved.Name);
        var english = await _fixture.Client.GetAsJsonAsync<AddressTypeNameResponse>(
            $"{NamesUrl(_fixture.NaturalPersonAddressTypeId)}/en", TestAuthenticationMode.User);
        Assert.NotNull(english);
        Assert.Equal("Home", english.Name);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndDeletesOnlyRequestedTranslation()
    {
        var id = _fixture.NaturalPersonAddressTypeId;
        using var response = await _fixture.Client.DeleteAsync($"{NamesUrl(id)}/fr", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        using var missing = await _fixture.Client.GetAsync($"{NamesUrl(id)}/fr", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var english = await _fixture.Client.GetAsJsonAsync<AddressTypeNameResponse>($"{NamesUrl(id)}/en", TestAuthenticationMode.User);
        Assert.NotNull(english);
        Assert.Equal("Home", english.Name);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyListForNewType()
    {
        var created = await _fixture.Client.PostAsJsonAsync<AddressTypeRequest, AddressTypeResponse>(
            "/api/v1/AddressTypes", new AddressTypeRequest { IsNaturalPersonAddressType = true }, TestAuthenticationMode.User);
        Assert.NotNull(created);
        using var response = await _fixture.Client.GetAsync(NamesUrl(created.Id), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<AddressTypeNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Empty(names);
    }
}
