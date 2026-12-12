using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.Locality;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class LocalitiesApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalitiesApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string LocalitiesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Fact]
    public async Task GetAll_ReturnsSeededLocalitiesForTunis()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LocalitiesUrl);
        request.Headers.AcceptLanguage.ParseAdd("ar");
        await EnsureBardoArabicNameExistsAsync();
        using var response = await _fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var areas = await response.Content.ReadFromJsonAsync<List<LocalityResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(areas);
        Assert.All(areas, area => Assert.Equal("TN-TU", area.AdministrativeAreaId));
        Assert.Contains(areas, area => area.Id == "TN-TU-BRD" && area.Code == "BRD" && area.Name == "باردو");
    }

    private async Task EnsureBardoArabicNameExistsAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.ReferenceDataContext>();
        if (!await context.LocalityNames.AnyAsync(row => row.LocalityId == "TN-TU-BRD" && row.LanguageId == "ar", TestContext.Current.CancellationToken))
            context.LocalityNames.Add(new() { LocalityId = "TN-TU-BRD", LanguageId = "ar", Name = "باردو" });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("ZQA")]
    [InlineData("ZQAA")]
    public async Task Create_ReturnsLocationUsingShortCodeAndPersistsCombinedId(string code)
    {
        var request = new LocalityRequest { Code = code };
        using var response = await _fixture.Client.PostAsJsonAsync(LocalitiesUrl, request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        Assert.EndsWith($"/Localities/{code}", response.Headers.Location.ToString());

        using var detailsResponse = await _fixture.Client.GetAsync(response.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, detailsResponse.StatusCode);
        var area = await detailsResponse.Content.ReadFromJsonAsync<LocalityDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(area);
        Assert.Equal(($"TN-TU-{code}", "TN-TU", code), (area.Id, area.AdministrativeAreaId, area.Code));
    }

    [Fact]
    public async Task Create_AcceptsAnElevenCharacterId()
    {
        const string areaCode = "QXB";
        using var areaResponse = await _fixture.Client.PostAsJsonAsync(
            "/api/v1/Countries/TN/AdministrativeAreas", new { Code = areaCode }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, areaResponse.StatusCode);

        using var response = await _fixture.Client.PostAsJsonAsync(
            $"/api/v1/Countries/TN/AdministrativeAreas/{areaCode}/Localities",
            new LocalityRequest { Code = "ABCD" }, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var locality = await response.Content.ReadFromJsonAsync<LocalityDetailsResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(locality);
        Assert.Equal("TN-QXB-ABCD", locality.Id);

        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/Localities/TN-QXB-ABCD/exists", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.True(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("TN", "BRD", HttpStatusCode.Conflict)]
    [InlineData("TN", "Q1A", HttpStatusCode.BadRequest)]
    [InlineData("ZZ", "ZQA", HttpStatusCode.NotFound)]
    public async Task Create_RejectsInvalidRequests(string countryId, string code, HttpStatusCode expected)
    {
        var request = new LocalityRequest { Code = code };
        using var response = await _fixture.Client.PostAsJsonAsync(
            $"/api/v1/Countries/{countryId}/AdministrativeAreas/TU/Localities", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }

    [Fact]
    public async Task Put_CannotChangeLocalityCode()
    {
        using var response = await _fixture.Client.PutAsJsonAsync(
            $"{LocalitiesUrl}/BRD", new LocalityRequest { Code = "ZZ" }, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.MethodNotAllowed, response.StatusCode);
    }

    [Fact]
    public async Task Delete_HidesLocalityAndItsLocalizedNames()
    {
        using var created = await _fixture.Client.PostAsJsonAsync(
            LocalitiesUrl, new LocalityRequest { Code = "ZQB" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);

        using var createdName = await _fixture.Client.PostAsJsonAsync(
            $"{LocalitiesUrl}/ZQB/names", new { LanguageId = "en", Name = "Test Area" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, createdName.StatusCode);

        using var response = await _fixture.Client.DeleteAsync($"{LocalitiesUrl}/ZQB", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var details = await _fixture.Client.GetAsync($"{LocalitiesUrl}/ZQB", TestContext.Current.CancellationToken);
        using var names = await _fixture.Client.GetAsync($"{LocalitiesUrl}/ZQB/names", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, details.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, names.StatusCode);

        using var existsResponse = await _fixture.Client.GetAsync("/api/v1/Localities/TN-TU-ZQB/exists", TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, existsResponse.StatusCode);
        Assert.False(await existsResponse.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Theory]
    [InlineData("TN-TU-BRD", true)]
    [InlineData("TN-TU-ZZZZ", false)]
    public async Task Exists_ReturnsWhetherIdExists(string id, bool expected)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Localities/{id}/exists", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundForMissingLocality()
    {
        using var response = await _fixture.Client.DeleteAsync($"{LocalitiesUrl}/ZZZ", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
