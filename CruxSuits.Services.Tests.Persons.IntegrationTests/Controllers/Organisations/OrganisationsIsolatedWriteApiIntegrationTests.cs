using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Organisations;

public sealed class OrganisationsIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly PersonsIntegrationFixture _fixture = new();

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Create_CreatesOrganisationAndReturnsCreatedResource()
    {
        using var response = await _fixture.Client.PostAsync(
            "/api/v1/Organisations",
            new OrganisationRequest { DisplayName = "Northwind Group", AlternateName = "Northwind", OrganisationTypeId = 1 },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var organisation = await response.Content.ReadFromJsonAsync<OrganisationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisation);
        Assert.NotEqual(Guid.Empty, organisation.Id);
        Assert.Equal("Northwind Group", organisation.DisplayName);
        Assert.Equal("Northwind", organisation.AlternateName);
        Assert.Equal(1, organisation.OrganisationTypeId);
        Assert.Contains($"/api/v1/Organisations/{organisation.Id}", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.Ordinal);

        var saved = await GetOrganisationAsync(organisation.Id);
        Assert.Equal("Northwind Group", saved.DisplayName);
        Assert.Equal("Northwind", saved.AlternateName);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsOrganisationChanges()
    {
        var organisationId = await CreateOrganisationAsync("Northwind Group", "Northwind");
        using var response = await _fixture.Client.PutAsync(
            $"/api/v1/Organisations/{organisationId}",
            new UpdateOrganisationRequest
            {
                DisplayName = "Northwind International",
                AlternateName = "Northwind Global",
                OrganisationTypeId = 1
            },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        var updated = await GetOrganisationAsync(organisationId);
        Assert.Equal("Northwind International", updated.DisplayName);
        Assert.Equal("Northwind Global", updated.AlternateName);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndSoftDeletesOrganisation()
    {
        var organisationId = await CreateOrganisationAsync("Northwind Group", "Northwind");
        using var response = await _fixture.Client.DeleteAsync($"/api/v1/Organisations/{organisationId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var deleted = await context.Organisations.IgnoreQueryFilters()
            .SingleAsync(organisation => organisation.Id == organisationId, TestContext.Current.CancellationToken);
        Assert.True(deleted.IsDeleted);

        using var getResponse = await _fixture.Client.GetAsync($"/api/v1/Organisations/{organisationId}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private async Task<Guid> CreateOrganisationAsync(string displayName, string alternateName)
    {
        using var response = await _fixture.Client.PostAsync(
            "/api/v1/Organisations",
            new OrganisationRequest { DisplayName = displayName, AlternateName = alternateName, OrganisationTypeId = 1 },
            TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var organisation = await response.Content.ReadFromJsonAsync<OrganisationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisation);
        return organisation.Id;
    }

    private async Task<Organisation> GetOrganisationAsync(Guid id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.Organisations.SingleAsync(organisation => organisation.Id == id, TestContext.Current.CancellationToken);
    }
}
