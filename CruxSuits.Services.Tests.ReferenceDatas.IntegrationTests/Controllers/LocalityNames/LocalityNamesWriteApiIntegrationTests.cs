using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.LocalityName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.LocalityNames;

public sealed class LocalityNamesWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalityNamesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Theory]
    [InlineData("BRD", "en", "Test Name", HttpStatusCode.Conflict)]
    [InlineData("BRD", "zz", "Test Name", HttpStatusCode.BadRequest)]
    [InlineData("ZZZ", "en", "Test Name", HttpStatusCode.NotFound)]
    [InlineData("BRD", "en", "Le Bardo2", HttpStatusCode.BadRequest)]
    public async Task Create_RejectsInvalidRequests(string code, string language, string name, HttpStatusCode expected)
    {
        var request = new LocalityNameRequest { LanguageId = language, Name = name };
        using var response = await _fixture.Client.PostAsync($"{NamesUrl}/{code}/names", request, TestAuthenticationMode.User);

        Assert.Equal(expected, response.StatusCode);
    }
}
