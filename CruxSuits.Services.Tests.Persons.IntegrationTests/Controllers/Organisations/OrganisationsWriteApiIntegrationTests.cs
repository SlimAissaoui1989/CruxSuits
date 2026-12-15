using System.Net;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.Organisations;

public sealed class OrganisationsWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    [Fact]
    public async Task Create_ReturnsBadRequestWhenDisplayNameIsMissing()
    {
        using var response = await fixture.Client.PostAsync(
            "/api/v1/Organisations",
            new OrganisationRequest { DisplayName = string.Empty, AlternateName = "Northwind", OrganisationTypeId = 1 },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestWhenDisplayNameIsMissing()
    {
        using var response = await fixture.Client.PutAsync(
            $"/api/v1/Organisations/{PersonsIntegrationFixture.SeededOrganisationId}",
            new UpdateOrganisationRequest { DisplayName = string.Empty, AlternateName = "Northwind", OrganisationTypeId = 1 },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenOrganisationDoesNotExist()
    {
        using var response = await fixture.Client.PutAsync(
            $"/api/v1/Organisations/{Guid.NewGuid()}",
            new UpdateOrganisationRequest { DisplayName = "Northwind Group", OrganisationTypeId = 1 },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenOrganisationDoesNotExist()
    {
        using var response = await fixture.Client.DeleteAsync(
            $"/api/v1/Organisations/{Guid.NewGuid()}",
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
