using System.Net;
using System.Net.Http.Json;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeAreaName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.AdministrativeAreaNames;

public sealed class AdministrativeAreaNamesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas";

    private const string Names = "names";

    [Fact]
    public async Task Create_UsesTheAreaAndLanguageRoute()
    {
        await CreateAdministrativeAreaAsync("QC");

        using var createResponse = await _fixture.Client.PostAsync($"{NamesUrl}/QC/{Names}", new AdministrativeAreaNameRequest { LanguageId = "fr", Name = "Zone de test" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        Assert.EndsWith("/AdministrativeAreas/QC/names/fr", createResponse.Headers.Location.ToString());
    }

    [Fact]
    public async Task Update_UsesTheAreaAndLanguageRoute()
    {
        var nameUrl = await CreateAdministrativeAreaNameAsync("QC");

        using var updateResponse = await _fixture.Client.PutAsync(nameUrl, new AdministrativeAreaNameUpdateRequest { Name = "Nouvelle zone" }, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Empty(await updateResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        using var detailResponse = await _fixture.Client.GetAsync(nameUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, detailResponse.StatusCode);
        var updated = await detailResponse.Content.ReadFromJsonAsync<AdministrativeAreaNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(updated);
        Assert.Equal(("fr", "Nouvelle zone"), (updated.LanguageId, updated.Name));
    }

    [Fact]
    public async Task Delete_UsesTheAreaAndLanguageRoute()
    {
        var nameUrl = await CreateAdministrativeAreaNameAsync("QC");

        using var deleteResponse = await _fixture.Client.DeleteAsync(nameUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);
        using var missingResponse = await _fixture.Client.GetAsync(nameUrl, TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, missingResponse.StatusCode);
    }

    private async Task<string> CreateAdministrativeAreaNameAsync(string areaCode)
    {
        await CreateAdministrativeAreaAsync(areaCode);

        using var createResponse = await _fixture.Client.PostAsync(
            $"{NamesUrl}/{areaCode}/{Names}",
            new AdministrativeAreaNameRequest { LanguageId = "fr", Name = "Zone de test" },
            TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        Assert.NotNull(createResponse.Headers.Location);
        return createResponse.Headers.Location.ToString();
    }

    private async Task CreateAdministrativeAreaAsync(string areaCode)
    {
        using var areaResponse = await _fixture.Client.PostAsync(
            NamesUrl,
            new { Code = areaCode },
            TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.Created, areaResponse.StatusCode);
    }
}
