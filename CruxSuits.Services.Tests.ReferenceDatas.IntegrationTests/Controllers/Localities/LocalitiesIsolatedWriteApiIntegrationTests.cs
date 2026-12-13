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

public sealed class LocalitiesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string LocalitiesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Theory]
    [InlineData("ZQA")]
    [InlineData("ZQAA")]
    public async Task Create_ReturnsLocationUsingShortCodeAndPersistsCombinedId(string code)
    {
        var request = new LocalityRequest { Code = code };
        using var response = await _fixture.Client.PostAsync(LocalitiesUrl, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/Localities/{code}", response.Headers.Location.ToString());

        using var detailsResponse = await _fixture.Client.GetAsync(response.Headers.Location.ToString(), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        var area = await detailsResponse.Content.ReadFromJsonAsync<LocalityDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(area);
        Assert.Equal(($"TN-TU-{code}", "TN-TU", code), (area.Id, area.AdministrativeAreaId, area.Code));
    }

    [Fact]
    public async Task Create_AcceptsAnElevenCharacterId()
    {
        const string areaCode = "QXB";
        using var areaResponse = await _fixture.Client.PostAsync("/api/v1/Countries/TN/AdministrativeAreas", new { Code = areaCode }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, areaResponse.StatusCode);

        using var response = await _fixture.Client.PostAsync($"/api/v1/Countries/TN/AdministrativeAreas/{areaCode}/Localities", new LocalityRequest { Code = "ABCD" }, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var locality = await response.Content.ReadFromJsonAsync<LocalityDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(locality);
        Assert.Equal("TN-QXB-ABCD", locality.Id);

        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/Localities/TN-QXB-ABCD/exists", TestAuthenticationMode.Service);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.True(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Delete_HidesLocalityAndItsLocalizedNames()
    {
        using var created = await _fixture.Client.PostAsync(LocalitiesUrl, new LocalityRequest { Code = "ZQB" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var createdName = await _fixture.Client.PostAsync($"{LocalitiesUrl}/ZQB/names", new { LanguageId = "en", Name = "Test Area" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, createdName.StatusCode);

        using var response = await _fixture.Client.DeleteAsync($"{LocalitiesUrl}/ZQB", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var details = await _fixture.Client.GetAsync($"{LocalitiesUrl}/ZQB", TestAuthenticationMode.User);
        using var names = await _fixture.Client.GetAsync($"{LocalitiesUrl}/ZQB/names", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, details.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, names.StatusCode);

        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/Localities/TN-TU-ZQB/exists", TestAuthenticationMode.Service);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.False(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }
}
