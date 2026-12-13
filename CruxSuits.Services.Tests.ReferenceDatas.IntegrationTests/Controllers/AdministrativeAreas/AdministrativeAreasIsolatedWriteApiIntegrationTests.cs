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

public sealed class AdministrativeAreasIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string AreasUrl = "/api/v1/Countries/TN/AdministrativeAreas";

    [Theory]
    [InlineData("QA")]
    [InlineData("QAA")]
    public async Task Create_ReturnsLocationUsingShortCodeAndPersistsCombinedId(string code)
    {
        var request = new AdministrativeAreaRequest { Code = code };
        using var response = await _fixture.Client.PostAsync(AreasUrl, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/AdministrativeAreas/{code}", response.Headers.Location.ToString());

        using var detailsResponse = await _fixture.Client.GetAsync(response.Headers.Location.ToString(), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        var area = await detailsResponse.Content.ReadFromJsonAsync<AdministrativeAreaDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(area);
        Assert.Equal(($"TN-{code}", "TN", code), (area.Id, area.CountryId, area.Code));
    }

    [Fact]
    public async Task Delete_HidesAreaAndItsLocalizedNames()
    {
        using var created = await _fixture.Client.PostAsync(AreasUrl, new AdministrativeAreaRequest { Code = "QB" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var createdName = await _fixture.Client.PostAsync($"{AreasUrl}/QB/names", new { LanguageId = "en", Name = "Test Area" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, createdName.StatusCode);

        using var response = await _fixture.Client.DeleteAsync($"{AreasUrl}/QB", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var details = await _fixture.Client.GetAsync($"{AreasUrl}/QB", TestAuthenticationMode.User);
        using var names = await _fixture.Client.GetAsync($"{AreasUrl}/QB/names", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, details.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, names.StatusCode);

        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/AdministrativeAreas/TN-QB/exists", TestAuthenticationMode.Service);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.False(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }
}
