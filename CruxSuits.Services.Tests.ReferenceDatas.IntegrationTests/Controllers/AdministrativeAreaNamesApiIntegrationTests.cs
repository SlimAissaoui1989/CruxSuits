using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeAreaName;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class AdministrativeAreaNamesApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public AdministrativeAreaNamesApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas";
    private const string Names = "names";

    [Fact]
    public async Task GetAll_ReturnsThreeSeededNamesForSfax()
    {
        await EnsureSfaxTranslationsExistAsync();
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/SF/{Names}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<List<AdministrativeAreaNameResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(new[] { "ar", "en", "fr" }, names.Select(name => name.LanguageId).Order().ToArray());
    }

    [Theory]
    [InlineData("en", "Sfax Governorate")]
    [InlineData("ar", "ولاية صفاقس")]
    [InlineData("fr", "Gouvernorat de Sfax")]
    public async Task GetByLanguage_ReturnsSeededName(string language, string expected)
    {
        await EnsureSfaxTranslationsExistAsync();
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/SF/{Names}/{language}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var name = await response.Content.ReadFromJsonAsync<AdministrativeAreaNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(name);
        Assert.Equal((language, expected), (name.LanguageId, name.Name));
    }

    private async Task EnsureSfaxTranslationsExistAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.ReferenceDataContext>();
        foreach (var (language, name) in new[] { ("en", "Sfax Governorate"), ("ar", "ولاية صفاقس"), ("fr", "Gouvernorat de Sfax") })
            if (!await context.AdministrativeAreaNames.AnyAsync(row => row.AdministrativeAreaId == "TN-SF" && row.LanguageId == language, TestContext.Current.CancellationToken))
                context.AdministrativeAreaNames.Add(new() { AdministrativeAreaId = "TN-SF", LanguageId = language, Name = name });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CreateUpdateAndDelete_UseTheSameAreaAndLanguageRoute()
    {
        using var areaResponse = await _fixture.Client.PostAsJsonAsync(
            "/api/v1/Countries/TN/AdministrativeAreas", new { Code = "QC" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, areaResponse.StatusCode);

        using var createResponse = await _fixture.Client.PostAsJsonAsync(
            $"{NamesUrl}/QC/{Names}",
            new AdministrativeAreaNameRequest { LanguageId = "fr", Name = "Zone de test" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        Assert.EndsWith("/AdministrativeAreas/QC/names/fr", createResponse.Headers.Location.ToString());

        using var updateResponse = await _fixture.Client.PutAsJsonAsync(
            createResponse.Headers.Location,
            new AdministrativeAreaNameUpdateRequest { Name = "Nouvelle zone" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Empty(await updateResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var detailResponse = await _fixture.Client.GetAsync(createResponse.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var updated = await detailResponse.Content.ReadFromJsonAsync<AdministrativeAreaNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(("fr", "Nouvelle zone"), (updated.LanguageId, updated.Name));

        using var deleteResponse = await _fixture.Client.DeleteAsync(createResponse.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        using var missingResponse = await _fixture.Client.GetAsync(createResponse.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Theory]
    [InlineData("SF", "en", "Test Name", HttpStatusCode.Conflict)]
    [InlineData("SF", "zz", "Test Name", HttpStatusCode.BadRequest)]
    [InlineData("XX", "en", "Test Name", HttpStatusCode.NotFound)]
    [InlineData("SF", "en", "Sfax2", HttpStatusCode.BadRequest)]
    public async Task Create_RejectsInvalidRequests(string code, string language, string name, HttpStatusCode expected)
    {
        var request = new AdministrativeAreaNameRequest { LanguageId = language, Name = name };
        using var response = await _fixture.Client.PostAsJsonAsync($"{NamesUrl}/{code}/names", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }
}
