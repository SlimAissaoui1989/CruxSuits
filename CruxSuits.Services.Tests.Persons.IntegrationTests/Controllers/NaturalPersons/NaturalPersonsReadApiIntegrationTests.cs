using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using CruxSuits.Tests.Shared;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.NaturalPersons;

public sealed class NaturalPersonsReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Fact]
    public async Task GetAll_ReturnsSeededNaturalPerson()
    {
        using var response = await fixture.Client.GetAsync("/api/v1/NaturalPersons", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var people = await response.Content.ReadFromJsonAsync<NaturalPersonResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(people);
        Assert.Contains(people, person => person.Id == PersonsIntegrationFixture.SeededNaturalPersonId
            && person.FirstName == "Alice" && person.LastName == "Martin");
    }

    [Fact]
    public async Task GetById_ReturnsSeededNaturalPerson()
    {
        using var response = await fixture.Client.GetAsync(
            $"/api/v1/NaturalPersons/{PersonsIntegrationFixture.SeededNaturalPersonId}",
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var person = await response.Content.ReadFromJsonAsync<NaturalPersonResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(person);
        Assert.Equal(PersonsIntegrationFixture.SeededNaturalPersonId, person.Id);
        Assert.Equal("Alice", person.FirstName);
        Assert.Equal("Martin", person.LastName);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenNaturalPersonDoesNotExist()
    {
        using var response = await fixture.Client.GetAsync(
            $"/api/v1/NaturalPersons/{Guid.NewGuid()}",
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
