using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeAreaName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.AdministrativeAreaNames;

public sealed class AdministrativeAreaNamesWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public AdministrativeAreaNamesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas";

    [Theory]
    [InlineData("SF", "en", "Test Name", HttpStatusCode.Conflict)]
    [InlineData("SF", "zz", "Test Name", HttpStatusCode.BadRequest)]
    [InlineData("XX", "en", "Test Name", HttpStatusCode.NotFound)]
    [InlineData("SF", "en", "Sfax2", HttpStatusCode.BadRequest)]
    public async Task Create_RejectsInvalidRequests(string code, string language, string name, HttpStatusCode expected)
    {
        var request = new AdministrativeAreaNameRequest { LanguageId = language, Name = name };
        using var response = await _fixture.Client.PostAsync($"{NamesUrl}/{code}/names", request, TestAuthenticationMode.User);

        Assert.Equal(expected, response.StatusCode);
    }
}
