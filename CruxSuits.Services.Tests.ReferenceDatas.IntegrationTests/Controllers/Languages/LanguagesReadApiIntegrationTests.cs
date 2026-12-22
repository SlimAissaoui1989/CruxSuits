using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.ReferenceDatas.Language;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Languages;

public sealed class LanguagesReadApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LanguagesReadApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    [Fact]
    public async Task GetAll_ReturnsSeededLanguages()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Languages", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var languages = await response.Content.ReadFromJsonAsync<LanguageResponse[]>(TestContext.Current.CancellationToken);
        Assert.NotNull(languages);
        var languageIds = languages.Select(language => language.Id).ToArray();

        Assert.Contains("en", languageIds);
        Assert.Contains("fr", languageIds);
        Assert.Contains("ar", languageIds);
    }

    [Fact]
    public async Task GetById_ReturnsSeededLanguageDetails()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Languages/ar", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var language = await response.Content.ReadFromJsonAsync<LanguageResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(language);
        Assert.Equal("ar", language.Id);
        Assert.Equal("Arabic", language.EnglishName);
        Assert.Equal("العربية", language.NativeName);
        Assert.True(language.IsRightToLeft);
    }

    [Fact]
    public async Task GetById_ReturnsNotFoundWhenLanguageDoesNotExist()
    {
        using var response = await _fixture.Client.GetAsync("/api/v1/Languages/ZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
