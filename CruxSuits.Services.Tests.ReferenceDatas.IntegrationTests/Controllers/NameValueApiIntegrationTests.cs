using CruxSuits.Tests.Shared;
using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

public sealed class NameValueApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    [Theory]
    [InlineData("/api/v1/Countries/TN/names/fr/value", "Tunisie")]
    [InlineData("/api/v1/AdministrativeAreas/TN-SF/names/fr/value", "Gouvernorat de Sfax")]
    [InlineData("/api/v1/Localities/TN-TU-BRD/names/fr/value", "Le Bardo")]
    public async Task GetNameValue_ReturnsJsonString(string path, string expected)
    {
        await EnsureTestNameDataExistsAsync();
        using var response = await fixture.Client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("application/json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(expected, await response.Content.ReadFromJsonAsync<string>(TestContext.Current.CancellationToken));
    }

    private async Task EnsureTestNameDataExistsAsync()
    {
        await using var scope = fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        if (!await context.Languages.AnyAsync(item => item.Id == "fr", TestContext.Current.CancellationToken))
            context.Languages.Add(new() { Id = "fr", EnglishName = "French", NativeName = "Français" });
        if (!await context.Currencies.AnyAsync(item => item.Id == "TND", TestContext.Current.CancellationToken))
            context.Currencies.Add(new() { Id = "TND", NumericCode = "788" });
        if (!await context.Countries.AnyAsync(item => item.Id == "TN", TestContext.Current.CancellationToken))
            context.Countries.Add(new() { Id = "TN", Alpha3Code = "TUN", NumericCode = "788", CurrencyId = "TND" });
        if (!await context.AdministrativeAreas.AnyAsync(item => item.Id == "TN-SF", TestContext.Current.CancellationToken))
            context.AdministrativeAreas.Add(new() { Id = "TN-SF", CountryId = "TN", Code = "SF" });
        if (!await context.AdministrativeAreas.AnyAsync(item => item.Id == "TN-TU", TestContext.Current.CancellationToken))
            context.AdministrativeAreas.Add(new() { Id = "TN-TU", CountryId = "TN", Code = "TU" });
        if (!await context.Localities.AnyAsync(item => item.Id == "TN-TU-BRD", TestContext.Current.CancellationToken))
            context.Localities.Add(new() { Id = "TN-TU-BRD", AdministrativeAreaId = "TN-TU", Code = "BRD" });
        if (!await context.CountryNames.AnyAsync(item => item.CountryId == "TN" && item.LanguageId == "fr", TestContext.Current.CancellationToken))
            context.CountryNames.Add(new() { CountryId = "TN", LanguageId = "fr", Name = "Tunisie", Nationality = "Tunisien" });
        if (!await context.AdministrativeAreaNames.AnyAsync(item => item.AdministrativeAreaId == "TN-SF" && item.LanguageId == "fr", TestContext.Current.CancellationToken))
            context.AdministrativeAreaNames.Add(new() { AdministrativeAreaId = "TN-SF", LanguageId = "fr", Name = "Gouvernorat de Sfax" });
        if (!await context.LocalityNames.AnyAsync(item => item.LocalityId == "TN-TU-BRD" && item.LanguageId == "fr", TestContext.Current.CancellationToken))
            context.LocalityNames.Add(new() { LocalityId = "TN-TU-BRD", LanguageId = "fr", Name = "Le Bardo" });
        await context.SaveChangesAsync(TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData("/api/v1/Countries/ZZ/names/fr/value")]
    [InlineData("/api/v1/Countries/TN/names/zz/value")]
    [InlineData("/api/v1/AdministrativeAreas/TN-ZZZ/names/fr/value")]
    [InlineData("/api/v1/AdministrativeAreas/TN-SF/names/zz/value")]
    [InlineData("/api/v1/Localities/TN-TU-ZZZZ/names/fr/value")]
    [InlineData("/api/v1/Localities/TN-TU-BRD/names/zz/value")]
    public async Task GetNameValue_WhenResourceOrTranslationIsMissing_ReturnsNotFound(string path)
    {
        using var response = await fixture.Client.GetAsync(path, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("/api/v1/Countries/TN/names/fr/value")]
    [InlineData("/api/v1/AdministrativeAreas/TN-SF/names/fr/value")]
    [InlineData("/api/v1/Localities/TN-TU-BRD/names/fr/value")]
    public async Task GetNameValue_WhenTokenIsNotForAService_ReturnsForbidden(string path)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, path);
        request.Headers.Add(TestAuthenticationHandler.UserTokenHeader, "true");
        using var response = await fixture.Client.SendAsync(request, TestContext.Current.CancellationToken);

        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
