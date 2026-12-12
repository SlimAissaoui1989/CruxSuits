using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.LocalityName;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class LocalityNamesApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalityNamesApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;
    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Fact]
    public async Task GetAll_ReturnsThreeSeededNamesForBardo()
    {
        await EnsureBardoTranslationsExistAsync();
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/BRD/names", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var names = await response.Content.ReadFromJsonAsync<List<LocalityNameResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(names);
        Assert.Equal(new[] { "ar", "en", "fr" }, names.Select(name => name.LanguageId).Order().ToArray());
    }

    [Theory]
    [InlineData("en", "Le Bardo")]
    [InlineData("ar", "باردو")]
    [InlineData("fr", "Le Bardo")]
    public async Task GetByLanguage_ReturnsSeededName(string language, string expected)
    {
        await EnsureBardoTranslationsExistAsync();
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/BRD/names/{language}", TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var name = await response.Content.ReadFromJsonAsync<LocalityNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(name);
        Assert.Equal((language, expected), (name.LanguageId, name.Name));
    }

    private async Task EnsureBardoTranslationsExistAsync()
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        foreach (var (language, name) in new[] { ("ar", "باردو"), ("en", "Le Bardo"), ("fr", "Le Bardo") })
            if (!await context.LocalityNames.AnyAsync(row => row.LocalityId == "TN-TU-BRD" && row.LanguageId == language, TestContext.Current.CancellationToken))
                context.LocalityNames.Add(new() { LocalityId = "TN-TU-BRD", LanguageId = language, Name = name });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task CreateUpdateAndDelete_UseTheSameAreaAndLanguageRoute()
    {
        using var areaResponse = await _fixture.Client.PostAsJsonAsync(
            "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities", new { Code = "ZQC" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, areaResponse.StatusCode);

        using var createResponse = await _fixture.Client.PostAsJsonAsync(
            $"{NamesUrl}/ZQC/names",
            new LocalityNameRequest { LanguageId = "fr", Name = "Zone de test" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        Assert.EndsWith("/Localities/ZQC/names/fr", createResponse.Headers.Location.ToString());

        using var updateResponse = await _fixture.Client.PutAsJsonAsync(
            createResponse.Headers.Location,
            new LocalityNameUpdateRequest { Name = "Nouvelle zone" }, ApiJsonOptions, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Empty(await updateResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var detailResponse = await _fixture.Client.GetAsync(createResponse.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var updated = await detailResponse.Content.ReadFromJsonAsync<LocalityNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(("fr", "Nouvelle zone"), (updated.LanguageId, updated.Name));

        using var deleteResponse = await _fixture.Client.DeleteAsync(createResponse.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        using var missingResponse = await _fixture.Client.GetAsync(createResponse.Headers.Location, TestContext.Current.CancellationToken);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    [Theory]
    [InlineData("BRD", "en", "Test Name", HttpStatusCode.Conflict)]
    [InlineData("BRD", "zz", "Test Name", HttpStatusCode.BadRequest)]
    [InlineData("ZZZ", "en", "Test Name", HttpStatusCode.NotFound)]
    [InlineData("BRD", "en", "Le Bardo2", HttpStatusCode.BadRequest)]
    public async Task Create_RejectsInvalidRequests(string code, string language, string name, HttpStatusCode expected)
    {
        var request = new LocalityNameRequest { LanguageId = language, Name = name };
        using var response = await _fixture.Client.PostAsJsonAsync($"{NamesUrl}/{code}/names", request, ApiJsonOptions, TestContext.Current.CancellationToken);

        Assert.Equal(expected, response.StatusCode);
    }
}
