using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Organisations;

public sealed class OrganisationsReadApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Fact]
    public async Task GetAll_ReturnsSeededOrganisation()
    {
        using var response = await fixture.Client.GetAsync("/api/v1/Organisations", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var organisations = await response.Content.ReadFromJsonAsync<OrganisationResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisations);
        Assert.Contains(organisations, organisation => organisation.Id == PersonsIntegrationFixture.SeededOrganisationId
            && organisation.DisplayName == "Northwind Group"
            && organisation.AlternateName == "Northwind");
    }

    [Fact]
    public async Task GetById_ReturnsSeededOrganisation()
    {
        using var response = await fixture.Client.GetAsync(
            $"/api/v1/Organisations/{PersonsIntegrationFixture.SeededOrganisationId}",
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var organisation = await response.Content.ReadFromJsonAsync<OrganisationResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(organisation);
        Assert.Equal(PersonsIntegrationFixture.SeededOrganisationId, organisation.Id);
        Assert.Equal("Northwind Group", organisation.DisplayName);
        Assert.Equal("Northwind", organisation.AlternateName);
        Assert.Equal(1, organisation.OrganisationTypeId);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenOrganisationDoesNotExist()
    {
        using var response = await fixture.Client.GetAsync(
            $"/api/v1/Organisations/{Guid.NewGuid()}",
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
