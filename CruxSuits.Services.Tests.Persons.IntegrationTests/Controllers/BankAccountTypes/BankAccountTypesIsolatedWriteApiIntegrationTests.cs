using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypes;

public sealed class BankAccountTypesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private const string Url = "/api/v1/BankAccountTypes";
    private readonly PersonsIntegrationFixture _fixture = new();

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));
    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Create_ReturnsCreatedAndPersistsAvailability(bool naturalPerson, bool organisation)
    {
        var request = new BankAccountTypeRequest
        {
            IsNaturalPersonBankAccountType = naturalPerson,
            IsOrganisationBankAccountType = organisation
        };
        using var response = await _fixture.Client.PostAsync(Url, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var type = await response.Content.ReadFromJsonAsync<BankAccountTypeResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(type);
        Assert.True(type.Id > 0);
        Assert.Contains($"{Url}/{type.Id}", response.Headers.Location?.ToString() ?? "", StringComparison.OrdinalIgnoreCase);
        var saved = await _fixture.Client.GetAsJsonAsync<BankAccountTypeResponse>($"{Url}/{type.Id}", TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(naturalPerson, saved.IsNaturalPersonBankAccountType);
        Assert.Equal(organisation, saved.IsOrganisationBankAccountType);
    }

    [Theory]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public async Task Update_ReturnsNoContentAndPersistsAvailability(bool naturalPerson, bool organisation)
    {
        var url = $"{Url}/{_fixture.SharedBankAccountTypeId}";
        using var response = await _fixture.Client.PutAsync(url, new BankAccountTypeRequest
        {
            IsNaturalPersonBankAccountType = naturalPerson,
            IsOrganisationBankAccountType = organisation
        }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var saved = await _fixture.Client.GetAsJsonAsync<BankAccountTypeResponse>(url, TestAuthenticationMode.User);
        Assert.NotNull(saved);
        Assert.Equal(naturalPerson, saved.IsNaturalPersonBankAccountType);
        Assert.Equal(organisation, saved.IsOrganisationBankAccountType);
        Assert.Equal("Shared account", saved.Name);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndHidesType()
    {
        var url = $"{Url}/{_fixture.SharedBankAccountTypeId}";
        using var response = await _fixture.Client.DeleteAsync(url, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        using var read = await _fixture.Client.GetAsync(url, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, read.StatusCode);
    }
}
