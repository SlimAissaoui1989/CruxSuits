using CruxSuits.Tests.Shared;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.NameValue;

public sealed class NameValueReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public NameValueReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Theory]
    [InlineData("/api/v1/Countries/TN/names/fr/value", "Tunisie")]
    [InlineData("/api/v1/AdministrativeAreas/TN-SF/names/fr/value", "Gouvernorat de Sfax")]
    [InlineData("/api/v1/Localities/TN-TU-BRD/names/fr/value", "Le Bardo")]
    public async Task GetNameValue_ReturnsJsonString(string path, string expected)
    {
        using var response = await _fixture.Client.GetAsync(path, TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<string>(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("/api/v1/Countries/ZZ/names/fr/value")]
    [InlineData("/api/v1/Countries/TN/names/zz/value")]
    [InlineData("/api/v1/AdministrativeAreas/TN-ZZZ/names/fr/value")]
    [InlineData("/api/v1/AdministrativeAreas/TN-SF/names/zz/value")]
    [InlineData("/api/v1/Localities/TN-TU-ZZZZ/names/fr/value")]
    [InlineData("/api/v1/Localities/TN-TU-BRD/names/zz/value")]
    public async Task GetNameValue_WhenResourceOrTranslationIsMissing_ReturnsNotFound(string path)
    {
        using var response = await _fixture.Client.GetAsync(path, TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/v1/Countries/TN/names/fr/value")]
    [InlineData("/api/v1/AdministrativeAreas/TN-SF/names/fr/value")]
    [InlineData("/api/v1/Localities/TN-TU-BRD/names/fr/value")]
    public async Task GetNameValue_WhenTokenIsNotForAService_ReturnsForbidden(string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
