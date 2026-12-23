using System.Net;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.ReferenceDatas.CountryName;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.CountryNames;

public sealed class CountryNamesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Update_UpdatesNameAndNationalityAndPreservesCountryAndLanguage()
    {
        var request = new CountryNameUpdateRequest
        {
            Name = "Testland Updated",
            Nationality = "Testlander"
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Countries/US/names/en", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var updated = await context.CountryNames.SingleAsync(name => name.CountryId == "US" && name.LanguageId == "en", TestContext.Current.CancellationToken);
        Assert.Equal("US", updated.CountryId);
        Assert.Equal("en", updated.LanguageId);
        Assert.Equal(request.Name, updated.Name);
        Assert.Equal(request.Nationality, updated.Nationality);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        var request = new CountryNameUpdateRequest
        {
            Name = "Testland Updated",
            Nationality = "Testlander"
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Countries/QJ/names/en", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTranslationAndReturnsNoContent()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Countries/US/names/en", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Countries/US/names/en", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        Assert.False(await context.CountryNames.AnyAsync(
            name => name.CountryId == "US" && name.LanguageId == "en",
            TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Countries/QJ/names/en", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
