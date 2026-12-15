using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Shared.DTOs.ReferenceDatas.LocalityName;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.LocalityNames;

public sealed class LocalityNamesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LocalityNamesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private const string NamesUrl = "/api/v1/Countries/TN/AdministrativeAreas/TU/Localities";

    [Fact]
    public async Task GetAll_ReturnsThreeSeededNamesForBardo()
    {
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/BRD/names", TestAuthenticationMode.User);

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
        using var response = await _fixture.Client.GetAsync($"{NamesUrl}/BRD/names/{language}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var name = await response.Content.ReadFromJsonAsync<LocalityNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(name);
        Assert.Equal((language, expected), (name.LanguageId, name.Name));
    }
}
