using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.AdministrativeAreas;

public sealed class AdministrativeAreasWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public AdministrativeAreasWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string AreasUrl = "/api/v1/Countries/TN/AdministrativeAreas";

    [Theory]
    [InlineData("TN", "SF", HttpStatusCode.Conflict)]
    [InlineData("TN", "Q1", HttpStatusCode.BadRequest)]
    [InlineData("ZZ", "QA", HttpStatusCode.NotFound)]
    public async Task Create_RejectsInvalidRequests(string countryId, string code, HttpStatusCode expected)
    {
        var request = new AdministrativeAreaRequest { Code = code };
        using var response = await _fixture.Client.PostAsync($"/api/v1/Countries/{countryId}/AdministrativeAreas", request, TestAuthenticationMode.User);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Put_CannotChangeAreaCode()
    {
        using var response = await _fixture.Client.PutAsync($"{AreasUrl}/SF", new AdministrativeAreaRequest { Code = "ZZ" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundForMissingArea()
    {
        using var response = await _fixture.Client.DeleteAsync($"{AreasUrl}/ZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
