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

public sealed class LocalitiesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalitiesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private const string LocalitiesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Fact]
    public async Task GetAll_ReturnsSeededLocalitiesForTunis()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, LocalitiesUrl);
        request.Headers.AcceptLanguage.ParseAdd("ar");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var areas = await response.Content.ReadFromJsonAsync<List<LocalityResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(areas);
        Assert.All(areas, area => Assert.Equal("TN-TU", area.AdministrativeAreaId));
        Assert.Contains(areas, area => area.Id == "TN-TU-BRD" && area.Code == "BRD" && area.Name == "باردو");
    }

    [Theory]
    [InlineData("TN-TU-BRD", true)]
    [InlineData("TN-TU-ZZZZ", false)]
    public async Task Exists_ReturnsWhetherIdExists(string id, bool expected)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/Localities/{id}/exists", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }
}
