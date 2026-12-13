using System.Net;
using System.Net.Http.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Shared.DTOs.ReferenceDatas.CurrencyName;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.CurrencyNames;

public sealed class CurrencyNamesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    [Fact]
    public async Task Create_ReturnsCreatedAndPersistsTranslation()
    {
        var request = new CurrencyNameRequest { LanguageId = "fr", Name = "Devise de test" };

        using var response = await _fixture.Client.PostAsync("/api/v1/Currencies/QXZ/names", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        using var getResponse = await _fixture.Client.GetAsync(response.Headers.Location.ToString(), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var translation = await getResponse.Content.ReadFromJsonAsync<CurrencyNameResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(translation);
        Assert.Equal(request.LanguageId, translation.LanguageId);
        Assert.Equal(request.Name, translation.Name);
    }

    [Fact]
    public async Task Create_ReturnsConflictWhenTranslationAlreadyExists()
    {
        var request = new CurrencyNameRequest { LanguageId = "en", Name = "Duplicate Name" };

        using var response = await _fixture.Client.PostAsync("/api/v1/Currencies/USD/names", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("Dollar2")]
    [InlineData("US-Dollar")]
    public async Task CreateAndUpdate_RejectInvalidNames(string name)
    {
        var createRequest = new CurrencyNameRequest { LanguageId = "fr", Name = name };
        var updateRequest = new CurrencyNameUpdateRequest { Name = name };

        using var createResponse = await _fixture.Client.PostAsync("/api/v1/Currencies/USD/names", createRequest, TestAuthenticationMode.User);
        using var updateResponse = await _fixture.Client.PutAsync("/api/v1/Currencies/USD/names/en", updateRequest, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, createResponse.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, updateResponse.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var names = await context.CurrencyNames.Where(translation => translation.CurrencyId == "USD").ToListAsync(TestContext.Current.CancellationToken);
        var original = Assert.Single(names, translation => translation.LanguageId == "en");
        Assert.Equal("US Dollar", original.Name);
    }

    [Fact]
    public async Task Update_UpdatesNameAndPreservesCurrencyAndLanguage()
    {
        var request = new CurrencyNameUpdateRequest
        {
            Name = "Test Currency Updated"
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Currencies/USD/names/en", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Empty(await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var updated = await context.CurrencyNames.SingleAsync(name => name.CurrencyId == "USD" && name.LanguageId == "en", TestContext.Current.CancellationToken);
        Assert.Equal("USD", updated.CurrencyId);
        Assert.Equal("en", updated.LanguageId);
        Assert.Equal(request.Name, updated.Name);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        var request = new CurrencyNameUpdateRequest
        {
            Name = "Test Currency Updated"
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Currencies/QXZ/names/en", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTranslationAndReturnsNoContent()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Currencies/USD/names/en", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Currencies/USD/names/en", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_ReturnsNotFoundWhenTranslationDoesNotExist()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Currencies/QXZ/names/en", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

}
