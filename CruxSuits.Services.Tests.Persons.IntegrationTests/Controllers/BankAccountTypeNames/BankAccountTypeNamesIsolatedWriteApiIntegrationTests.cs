using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypeNames;

public sealed class BankAccountTypeNamesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly PersonsIntegrationFixture _fixture = new();
    private static string NamesUrl(int id) => $"/api/v1/BankAccountTypes/{id}/names";

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));
    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Create_ReturnsCreatedAndPersistsTranslationAtNameLengthBoundary()
    {
        var id = _fixture.SharedBankAccountTypeId;
        var request = new BankAccountTypeNameRequest { LanguageId = "fr", Name = new string('a', 250) };

        using var response = await _fixture.Client.PostAsync(NamesUrl(id), request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<BankAccountTypeNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(created);
        Assert.Equal(id, created.BankAccountTypeId);
        Assert.Equal(request.LanguageId, created.LanguageId);
        Assert.Equal(request.Name, created.Name);
        var url = $"{NamesUrl(id)}/fr";
        Assert.Contains(url, response.Headers.Location?.ToString() ?? string.Empty, StringComparison.OrdinalIgnoreCase);
        var saved = await _fixture.Client.GetAsJsonAsync<BankAccountTypeNameResponse>(url, TestAuthenticationMode.User);
        Assert.Equal(created, saved);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndChangesOnlyName()
    {
        var id = _fixture.NaturalPersonBankAccountTypeId;
        var url = $"{NamesUrl(id)}/fr";
        using var response = await _fixture.Client.PutAsync(url,
            new UpdateBankAccountTypeNameRequest { Name = "Compte bancaire personnel" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var saved = await _fixture.Client.GetAsJsonAsync<BankAccountTypeNameResponse>(url, TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(id, saved.BankAccountTypeId);
        Assert.Equal("fr", saved.LanguageId);
        Assert.Equal("Compte bancaire personnel", saved.Name);
        var english = await _fixture.Client.GetAsJsonAsync<BankAccountTypeNameResponse>($"{NamesUrl(id)}/en", TestAuthenticationMode.User);
        Assert.NotNull(english);
        Assert.Equal("Personal account", english.Name);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndDeletesOnlyRequestedTranslation()
    {
        var id = _fixture.NaturalPersonBankAccountTypeId;
        using var response = await _fixture.Client.DeleteAsync($"{NamesUrl(id)}/fr", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        using var missing = await _fixture.Client.GetAsync($"{NamesUrl(id)}/fr", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        var english = await _fixture.Client.GetAsJsonAsync<BankAccountTypeNameResponse>($"{NamesUrl(id)}/en", TestAuthenticationMode.User);
        Assert.NotNull(english);
        Assert.Equal("Personal account", english.Name);
    }

    [Fact]
    public async Task GetAll_ReturnsEmptyListForNewType()
    {
        var created = await _fixture.Client.PostAsJsonAsync<BankAccountTypeRequest, BankAccountTypeResponse>(
            "/api/v1/BankAccountTypes", new BankAccountTypeRequest { IsNaturalPersonBankAccountType = true }, TestAuthenticationMode.User);
        Assert.NotNull(created);
        using var response = await _fixture.Client.GetAsync(NamesUrl(created.Id), TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<BankAccountTypeNameResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Empty(names);
    }
}
