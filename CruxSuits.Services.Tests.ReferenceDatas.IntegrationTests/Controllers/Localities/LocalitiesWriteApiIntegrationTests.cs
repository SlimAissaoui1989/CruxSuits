using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Localities;

public sealed class LocalitiesWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalitiesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private const string LocalitiesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Theory]
    [InlineData("TN", "BRD", HttpStatusCode.Conflict)]
    [InlineData("TN", "Q1A", HttpStatusCode.BadRequest)]
    [InlineData("ZZ", "ZQA", HttpStatusCode.NotFound)]
    public async Task Create_RejectsInvalidRequests(string countryId, string code, HttpStatusCode expected)
    {
        var request = new LocalityRequest { Code = code };
        using var response = await _fixture.Client.PostAsync($"/api/v1/Countries/{countryId}/AdministrativeAreas/TU/Localities", request, TestAuthenticationMode.User);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Put_CannotChangeLocalityCode()
    {
        using var response = await _fixture.Client.PutAsync($"{LocalitiesUrl}/BRD", new LocalityRequest { Code = "ZZ" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundForMissingLocality()
    {
        using var response = await _fixture.Client.DeleteAsync($"{LocalitiesUrl}/ZZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
