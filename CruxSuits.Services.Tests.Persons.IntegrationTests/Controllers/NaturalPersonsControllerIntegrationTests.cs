using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers;

[Collection(PersonsIntegrationCollection.Name)]
public sealed class NaturalPersonsControllerIntegrationTests
{
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };
    private readonly PersonsIntegrationFixture _fixture;

    public NaturalPersonsControllerIntegrationTests(PersonsIntegrationFixture fixture)
    {
        _fixture = fixture;
    }

    [Fact]
    public async Task Create_PersistsPersonWithGeneratedIdAndCombinedName()
    {
        using var response = await CreatePersonAsync("Anne-Marie", "O'Neil");
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.Created,
            $"Expected Create to return 201 Created but received {(int)response.StatusCode}: {responseBody}");

        using var json = JsonDocument.Parse(responseBody);
        var id = json.RootElement.GetProperty("Id").GetGuid();
        Assert.NotEqual(Guid.Empty, id);
        Assert.Equal("Anne-Marie", json.RootElement.GetProperty("FirstName").GetString());
        Assert.Equal("O'Neil", json.RootElement.GetProperty("LastName").GetString());

        var savedPerson = await GetPersonFromDatabaseAsync(id);
        Assert.Equal("Anne-Marie", savedPerson.FirstName);
        Assert.Equal("O'Neil", savedPerson.LastName);
        Assert.Equal("Anne-Marie O'Neil", savedPerson.DisplayName);
    }

    [Fact]
    public async Task GetAll_ReturnsCreatedPerson()
    {
        using var createResponse = await CreatePersonAsync("Alice", "Martin");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.GetAsync("/api/v1/NaturalPersons");
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.OK,
            $"Expected GetAll to return 200 OK but received {(int)response.StatusCode}: {responseBody}");

        using var json = JsonDocument.Parse(responseBody);
        var person = Assert.Single(json.RootElement.EnumerateArray(), item => item.GetProperty("Id").GetGuid() == id);
        Assert.Equal("Alice", person.GetProperty("FirstName").GetString());
        Assert.Equal("Martin", person.GetProperty("LastName").GetString());
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenPersonDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/NaturalPersons/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsPersonChanges()
    {
        using var createResponse = await CreatePersonAsync("Alice", "Martin");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.PutAsJsonAsync(
            $"/api/v1/NaturalPersons/{id}",
            new { FirstName = "Élodie", LastName = "De Martin", BirthDate = "1990-01-02" },
            ApiJsonOptions);
        var responseBody = await response.Content.ReadAsStringAsync();
        Assert.True(response.StatusCode == HttpStatusCode.NoContent,
            $"Expected Update to return 204 No Content but received {(int)response.StatusCode}: {responseBody}");
        Assert.Empty(responseBody);

        var updatedPerson = await GetPersonFromDatabaseAsync(id);
        Assert.Equal("Élodie", updatedPerson.FirstName);
        Assert.Equal("De Martin", updatedPerson.LastName);
        Assert.Equal("Élodie De Martin", updatedPerson.DisplayName);
        Assert.Equal(new DateOnly(1990, 1, 2), updatedPerson.BirthDate);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndSoftDeletesPerson()
    {
        using var createResponse = await CreatePersonAsync("Emma", "Bernard");
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        using var createdJson = JsonDocument.Parse(await createResponse.Content.ReadAsStringAsync());
        var id = createdJson.RootElement.GetProperty("Id").GetGuid();

        using var response = await _fixture.Client.DeleteAsync($"/api/v1/NaturalPersons/{id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var deletedPerson = await context.NaturalPersons.IgnoreQueryFilters().SingleAsync(person => person.Id == id);
        Assert.True(deletedPerson.IsDeleted);

        using var getResponse = await _fixture.Client.GetAsync($"/api/v1/NaturalPersons/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private Task<HttpResponseMessage> CreatePersonAsync(string firstName, string lastName) =>
        _fixture.Client.PostAsJsonAsync(
            "/api/v1/NaturalPersons",
            new NaturalPersonRequest { FirstName = firstName, LastName = lastName, /*NationalityId = "TN", BirthLocalityId = "TN-SF-SFX"*/ },
            ApiJsonOptions);

    private async Task<NaturalPerson> GetPersonFromDatabaseAsync(Guid id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.NaturalPersons.SingleAsync(person => person.Id == id);
    }
}
