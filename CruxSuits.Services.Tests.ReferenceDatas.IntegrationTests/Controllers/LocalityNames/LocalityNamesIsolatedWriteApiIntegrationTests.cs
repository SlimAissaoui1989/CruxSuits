using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.LocalityName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.LocalityNames;

public sealed class LocalityNamesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Fact]
    public async Task Create_UsesTheAreaAndLanguageRoute()
    {
        await CreateLocalityAsync("ZQC");

        using var createResponse = await _fixture.Client.PostAsync($"{NamesUrl}/ZQC/names", new LocalityNameRequest { LanguageId = "fr", Name = "Zone de test" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        Assert.EndsWith("/Localities/ZQC/names/fr", createResponse.Headers.Location.ToString());
    }

    [Fact]
    public async Task Update_UsesTheAreaAndLanguageRoute()
    {
        var nameUrl = await CreateLocalityNameAsync("ZQC");

        using var updateResponse = await _fixture.Client.PutAsync(nameUrl, new LocalityNameUpdateRequest { Name = "Nouvelle zone" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Empty(await updateResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var detailResponse = await _fixture.Client.GetAsync(nameUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var updated = await detailResponse.Content.ReadFromJsonAsync<LocalityNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(("fr", "Nouvelle zone"), (updated.LanguageId, updated.Name));
    }

    [Fact]
    public async Task Delete_UsesTheAreaAndLanguageRoute()
    {
        var nameUrl = await CreateLocalityNameAsync("ZQC");

        using var deleteResponse = await _fixture.Client.DeleteAsync(nameUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        using var missingResponse = await _fixture.Client.GetAsync(nameUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    private async Task<string> CreateLocalityNameAsync(string localityCode)
    {
        await CreateLocalityAsync(localityCode);

        using var createResponse = await _fixture.Client.PostAsync(
            $"{NamesUrl}/{localityCode}/names",
            new LocalityNameRequest { LanguageId = "fr", Name = "Zone de test" },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        return createResponse.Headers.Location.ToString();
    }

    private async Task CreateLocalityAsync(string localityCode)
    {
        using var localityResponse = await _fixture.Client.PostAsync(
            NamesUrl,
            new { Code = localityCode },
            TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, localityResponse.StatusCode);
    }
}
