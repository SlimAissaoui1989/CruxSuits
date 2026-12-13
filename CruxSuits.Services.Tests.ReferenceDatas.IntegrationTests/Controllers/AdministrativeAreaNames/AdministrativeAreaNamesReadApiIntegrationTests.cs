using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeAreaName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.AdministrativeAreaNames;

public sealed class AdministrativeAreaNamesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public AdministrativeAreaNamesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas";

    private const string Names = "names";

    [Fact]
    public async Task GetAll_ReturnsThreeSeededNamesForSfax()
    {
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/SF/{Names}", TestAuthenticationMode.User);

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
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/SF/{Names}/{language}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var name = await response.Content.ReadFromJsonAsync<AdministrativeAreaNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(name);
        Assert.Equal((language, expected), (name.LanguageId, name.Name));
    }
}
