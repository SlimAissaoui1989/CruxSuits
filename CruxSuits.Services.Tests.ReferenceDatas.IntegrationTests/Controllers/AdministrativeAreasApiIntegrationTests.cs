using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class AdministrativeAreasApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public AdministrativeAreasApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string AreasUrl = "/api/v1/Countries/TN/AdministrativeAreas";


    [Fact]
    public async Task GetAll_ReturnsSeededAreasForTunisia()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, AreasUrl);
        request.Headers.AcceptLanguage.ParseAdd("ar");
        await EnsureSfaxArabicNameExistsAsync();
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var areas = await response.Content.ReadFromJsonAsync<List<AdministrativeAreaResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(areas);
        Assert.All(areas, area => Assert.Equal("TN", area.CountryId));
        Assert.Contains(areas, area => area.Id == "TN-SF" && area.Code == "SF" && area.Name == "ولاية صفاقس");
    }

    private async Task EnsureSfaxArabicNameExistsAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.ReferenceDataContext>();
        if (!await context.AdministrativeAreaNames.AnyAsync(row => row.AdministrativeAreaId == "TN-SF" && row.LanguageId == "ar", TestContext.Current.CancellationToken))
            context.AdministrativeAreaNames.Add(new() { AdministrativeAreaId = "TN-SF", LanguageId = "ar", Name = "ولاية صفاقس" });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("QA")]
    [InlineData("QAA")]
    public async Task Create_ReturnsLocationUsingShortCodeAndPersistsCombinedId(string code)
    {
        var request = new AdministrativeAreaRequest { Code = code };
        using var response = await _fixture.Client.PostAsJsonAsync(AreasUrl, request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/AdministrativeAreas/{code}", response.Headers.Location.ToString());

        using var detailsResponse = await _fixture.Client.GetAsync(response.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        var area = await detailsResponse.Content.ReadFromJsonAsync<AdministrativeAreaDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(area);
        Assert.Equal(($"TN-{code}", "TN", code), (area.Id, area.CountryId, area.Code));
    }

    [Theory]
    [InlineData("TN", "SF", HttpStatusCode.Conflict)]
    [InlineData("TN", "Q1", HttpStatusCode.BadRequest)]
    [InlineData("ZZ", "QA", HttpStatusCode.NotFound)]
    public async Task Create_RejectsInvalidRequests(string countryId, string code, HttpStatusCode expected)
    {
        var request = new AdministrativeAreaRequest { Code = code };
        using var response = await _fixture.Client.PostAsJsonAsync(
            $"/api/v1/Countries/{countryId}/AdministrativeAreas", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Put_CannotChangeAreaCode()
    {
        using var response = await _fixture.Client.PutAsJsonAsync(
            $"{AreasUrl}/SF", new AdministrativeAreaRequest { Code = "ZZ" }, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task Delete_HidesAreaAndItsLocalizedNames()
    {
        using var created = await _fixture.Client.PostAsJsonAsync(
            AreasUrl, new AdministrativeAreaRequest { Code = "QB" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var createdName = await _fixture.Client.PostAsJsonAsync(
            $"{AreasUrl}/QB/names", new { LanguageId = "en", Name = "Test Area" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, createdName.StatusCode);

        using var response = await _fixture.Client.DeleteAsync($"{AreasUrl}/QB", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var details = await _fixture.Client.GetAsync($"{AreasUrl}/QB", TestContext.Current.CancellationToken);
        using var names = await _fixture.Client.GetAsync($"{AreasUrl}/QB/names", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, details.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, names.StatusCode);

        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/AdministrativeAreas/TN-QB/exists", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.False(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("TN-SF", true)]
    [InlineData("TN-ZZ", false)]
    public async Task Exists_ReturnsWhetherIdExists(string id, bool expected)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/AdministrativeAreas/{id}/exists", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundForMissingArea()
    {
        using var response = await _fixture.Client.DeleteAsync($"{AreasUrl}/ZZ", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
