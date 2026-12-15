using System.Net;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.NaturalPersons;

public sealed class NaturalPersonsWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Theory]
    [InlineData("A1ice", "Martin")]
    [InlineData("Alice", "Mart1n")]
    public async Task Create_ReturnsBadRequestWhenNameContainsDigits(string firstName, string lastName)
    {
        using var response = await fixture.Client.PostAsync(
            "/api/v1/NaturalPersons",
            new NaturalPersonRequest { FirstName = firstName, LastName = lastName },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestWhenNameIsInvalid()
    {
        using var response = await fixture.Client.PutAsync(
            $"/api/v1/NaturalPersons/{PersonsIntegrationFixture.SeededNaturalPersonId}",
            new UpdateNaturalPersonRequest { FirstName = "A1ice", LastName = "Martin" },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenNaturalPersonDoesNotExist()
    {
        using var response = await fixture.Client.PutAsync(
            $"/api/v1/NaturalPersons/{Guid.NewGuid()}",
            new UpdateNaturalPersonRequest { FirstName = "Alice", LastName = "Martin" },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenNaturalPersonDoesNotExist()
    {
        using var response = await fixture.Client.DeleteAsync(
            $"/api/v1/NaturalPersons/{Guid.NewGuid()}",
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
