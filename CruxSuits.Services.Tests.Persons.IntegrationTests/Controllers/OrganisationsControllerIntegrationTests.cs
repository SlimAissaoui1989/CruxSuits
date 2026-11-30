using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers;

[Collection(PersonsIntegrationCollection.Name)]
public sealed class OrganisationsControllerIntegrationTests
{
    private const int OrganisationTypeId = 1;
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };
    private readonly PersonsIntegrationFixture _fixture;

    public OrganisationsControllerIntegrationTests(PersonsIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Create_PersistsOrganisationWithGeneratedIdAndNames()
    {
        using var response = await CreateOrganisationAsync("Northwind Group", "Northwind");
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created,
            $"Expected Create to return 201 Created but received {(int)response.StatusCode}: {body}");

        using var json = JsonDocument.Parse(body);
        var id = json.RootElement.GetProperty("Id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("Northwind Group", json.RootElement.GetProperty("DisplayName").GetString());
        Assert.Equal("Northwind", json.RootElement.GetProperty("AlternateName").GetString());

        var saved = await GetOrganisationFromDatabaseAsync(id);
        Assert.Equal("Northwind Group", saved.DisplayName);
        Assert.Equal("Northwind", saved.AlternateName);
        Assert.Equal(OrganisationTypeId, saved.OrganisationTypeId);
    }

    [Fact]
    public async Task Create_ReturnsBadRequestWhenDisplayNameIsMissing()
    {
        await EnsureOrganisationTypeExistsAsync();
        using var response = await _fixture.Client.PostAsJsonAsync("/api/v1/Organisations", new
        {
            DisplayName = string.Empty,
            AlternateName = "Northwind",
            OrganisationTypeId
        }, ApiJsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAll_ReturnsCreatedOrganisation()
    {
        using var createResponse = await CreateOrganisationAsync("Northwind Group", "Northwind");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.GetAsync("/api/v1/Organisations");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var organisation = Assert.Single(json.RootElement.EnumerateArray(), item => item.GetProperty("Id").GetGuid() == id);
        Assert.Equal("Northwind Group", organisation.GetProperty("DisplayName").GetString());
        Assert.Equal("Northwind", organisation.GetProperty("AlternateName").GetString());
    }

    [Fact]
    public async Task GetById_ReturnsOrganisationDetails()
    {
        using var createResponse = await CreateOrganisationAsync("Northwind Group", "Northwind");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.GetAsync($"/api/v1/Organisations/{id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        using var json = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal(id, json.RootElement.GetProperty("Id").GetGuid());
        Assert.Equal("Northwind Group", json.RootElement.GetProperty("DisplayName").GetString());
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenOrganisationDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Organisations/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsOrganisationChanges()
    {
        using var createResponse = await CreateOrganisationAsync("Northwind Group", "Northwind");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.PutAsJsonAsync(
            $"/api/v1/Organisations/{id}",
            new { DisplayName = "Northwind International", AlternateName = "Northwind Global", OrganisationTypeId },
            ApiJsonOptions);
        var body = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.NoContent,
            $"Expected Update to return 204 No Content but received {(int)response.StatusCode}: {body}");
        Assert.Empty(body);

        var updated = await GetOrganisationFromDatabaseAsync(id);
        Assert.Equal("Northwind International", updated.DisplayName);
        Assert.Equal("Northwind Global", updated.AlternateName);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestWhenDisplayNameIsMissing()
    {
        using var createResponse = await CreateOrganisationAsync("Northwind Group", "Northwind");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.PutAsJsonAsync(
            $"/api/v1/Organisations/{id}",
            new { DisplayName = string.Empty, AlternateName = "Northwind", OrganisationTypeId },
            ApiJsonOptions);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenOrganisationDoesNotExist()
    {
        using var response = await _fixture.Client.PutAsJsonAsync(
            $"/api/v1/Organisations/{Guid.NewGuid()}",
            new { DisplayName = "Northwind Group", AlternateName = "Northwind", OrganisationTypeId },
            ApiJsonOptions);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndSoftDeletesOrganisation()
    {
        using var createResponse = await CreateOrganisationAsync("Northwind Group", "Northwind");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.DeleteAsync($"/api/v1/Organisations/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var deleted = await context.Organisations.IgnoreQueryFilters().SingleAsync(item => item.Id == id);
        Assert.True(deleted.IsDeleted);

        using var getResponse = await _fixture.Client.GetAsync($"/api/v1/Organisations/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenOrganisationDoesNotExist()
    {
        using var response = await _fixture.Client.DeleteAsync($"/api/v1/Organisations/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private async Task<HttpResponseMessage> CreateOrganisationAsync(string displayName, string alternateName)
    {
        await EnsureOrganisationTypeExistsAsync();
        return await _fixture.Client.PostAsJsonAsync("/api/v1/Organisations", new
        {
            DisplayName = displayName,
            AlternateName = alternateName,
            OrganisationTypeId
        }, ApiJsonOptions);
    }

    private async Task EnsureOrganisationTypeExistsAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        if (await context.Set<OrganisationType>().AnyAsync(item => item.Id == OrganisationTypeId))
            return;

        context.Set<OrganisationType>().Add(new OrganisationType
        {
            Id = OrganisationTypeId,
            CreatedDate = DateTime.UtcNow,
            IsDeleted = false
        });
        await context.SaveChangesAsync();
    }

    private async Task<Organisation> GetOrganisationFromDatabaseAsync(Guid id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.Organisations.SingleAsync(item => item.Id == id);
    }
}
