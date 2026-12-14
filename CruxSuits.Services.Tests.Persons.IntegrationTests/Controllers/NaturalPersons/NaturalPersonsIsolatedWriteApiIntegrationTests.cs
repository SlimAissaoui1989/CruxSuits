using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.NaturalPersons;

public sealed class NaturalPersonsIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly PersonsIntegrationFixture _fixture = new();

    public ValueTask InitializeAsync() => new(_fixture.InitializeAsync(TestContext.Current.CancellationToken));

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Create_CreatesNaturalPersonAndReturnsCreatedResource()
    {
        using var response = await _fixture.Client.PostAsync(
            "/api/v1/NaturalPersons",
            new NaturalPersonRequest { FirstName = "Anne-Marie", LastName = "O'Neil" },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var person = await response.Content.ReadFromJsonAsync<NaturalPersonResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(person);
        Assert.NotEqual(Guid.Empty, person.Id);
        Assert.Equal("Anne-Marie", person.FirstName);
        Assert.Equal("O'Neil", person.LastName);
        Assert.Contains($"/api/v1/NaturalPersons/{person.Id}", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.Ordinal);

        var savedPerson = await GetNaturalPersonAsync(person.Id);
        Assert.Equal("Anne-Marie O'Neil", savedPerson.DisplayName);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsNaturalPersonChanges()
    {
        var personId = await CreateNaturalPersonAsync("Alice", "Martin");
        using var response = await _fixture.Client.PutAsync(
            $"/api/v1/NaturalPersons/{personId}",
            new UpdateNaturalPersonRequest
            {
                FirstName = "Élodie",
                LastName = "De Martin",
                BirthDate = new DateOnly(1990, 1, 2)
            },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        var updatedPerson = await GetNaturalPersonAsync(personId);
        Assert.Equal("Élodie", updatedPerson.FirstName);
        Assert.Equal("De Martin", updatedPerson.LastName);
        Assert.Equal("Élodie De Martin", updatedPerson.DisplayName);
        Assert.Equal(new DateOnly(1990, 1, 2), updatedPerson.BirthDate);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndSoftDeletesNaturalPerson()
    {
        var personId = await CreateNaturalPersonAsync("Emma", "Bernard");
        using var response = await _fixture.Client.DeleteAsync($"/api/v1/NaturalPersons/{personId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        var deletedPerson = await context.NaturalPersons.IgnoreQueryFilters()
            .SingleAsync(person => person.Id == personId, TestContext.Current.CancellationToken);
        Assert.True(deletedPerson.IsDeleted);

        using var getResponse = await _fixture.Client.GetAsync($"/api/v1/NaturalPersons/{personId}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private async Task<Guid> CreateNaturalPersonAsync(string firstName, string lastName)
    {
        using var response = await _fixture.Client.PostAsync(
            "/api/v1/NaturalPersons",
            new NaturalPersonRequest { FirstName = firstName, LastName = lastName },
            TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var person = await response.Content.ReadFromJsonAsync<NaturalPersonResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(person);
        return person.Id;
    }

    private async Task<NaturalPerson> GetNaturalPersonAsync(Guid id)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<PersonContext>();
        return await context.NaturalPersons.SingleAsync(person => person.Id == id, TestContext.Current.CancellationToken);
    }
}
