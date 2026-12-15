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

public sealed class AdministrativeAreasReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public AdministrativeAreasReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private const string AreasUrl = "/api/v1/Countries/TN/AdministrativeAreas";

    [Fact]
    public async Task GetAll_ReturnsSeededAreasForTunisia()
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, AreasUrl);
        request.Headers.AcceptLanguage.ParseAdd("ar");
        using var response = await _fixture.Client.SendAsync(request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var areas = await response.Content.ReadFromJsonAsync<List<AdministrativeAreaResponse>>(TestContext.Current.CancellationToken);
        Assert.NotNull(areas);
        Assert.All(areas, area => Assert.Equal("TN", area.CountryId));
        Assert.Contains(areas, area => area.Id == "TN-SF" && area.Code == "SF" && area.Name == "ولاية صفاقس");
    }

    [Theory]
    [InlineData("TN-SF", true)]
    [InlineData("TN-ZZ", false)]
    public async Task Exists_ReturnsWhetherIdExists(string id, bool expected)
    {
        using var response = await _fixture.Client.GetAsync($"/api/v1/AdministrativeAreas/{id}/exists", TestAuthenticationMode.Service);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<bool>(TestContext.Current.CancellationToken));
    }
}
