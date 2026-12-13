using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.Localization;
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

public sealed class LanguagesIsolatedWriteApiIntegrationTests : IAsyncLifetime
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture = new();

    public async ValueTask InitializeAsync() => await _fixture.InitializeAsync();

    public ValueTask DisposeAsync() => new(_fixture.DisposeAsync());

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = null };

    [Fact]
    public async Task Create_CreatesLanguageAndReturnsCreatedAtGetById()
    {
        var request = new LanguageRequest
        {
            Id = "QX",
            EnglishName = "Test language",
            NativeName = "Test",
            IsRightToLeft = false
        };

        using var response = await _fixture.Client.PostAsync("/api/v1/Languages", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Contains("/api/v1/Languages/QX", response.Headers.Location?.ToString() ?? string.Empty, StringComparison.Ordinal);

        var createdLanguage = await response.Content.ReadFromJsonAsync<LanguageResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(createdLanguage);
        Assert.Equal("QX", createdLanguage.Id);
        Assert.Equal("Test language", createdLanguage.EnglishName);

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Languages/QX", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var language = await getResponse.Content.ReadFromJsonAsync<LanguageResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(language);
        Assert.Equal("Test language", language.EnglishName);
        Assert.Equal("Test", language.NativeName);
        Assert.False(language.IsRightToLeft);
    }

    [Fact]
    public async Task CreateUpdateAndRemove_RefreshSharedLanguageCatalogSnapshot()
    {
        const string languageId = "QW";
        using var factory = _fixture.Factory.WithWebHostBuilder(builder =>
        {
            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll<ILanguageCatalogCache>();
                services.AddSingleton<ILanguageCatalogCache, LanguageCatalogCache>();
                services.RemoveAll<IDistributedCache>();
                services.AddDistributedMemoryCache();
            });
        });

        using var client = _fixture.CreateClientWithTestEnvironment(factory);

        var cache = factory.Services.GetRequiredService<IDistributedCache>();
        var cacheKey = factory.Services.GetRequiredService<IOptions<LanguageCatalogCacheOptions>>().Value.RedisLanguageKey;

        async Task<LanguageResponse[]> ReadSharedSnapshotAsync()
        {
            var bytes = await cache.GetAsync(cacheKey);
            Assert.NotNull(bytes);
            var snapshot = JsonSerializer.Deserialize<LanguageResponse[]>(bytes, JsonOptions);
            Assert.NotNull(snapshot);
            return snapshot;
        }

        var createRequest = new LanguageRequest
        {
            Id = languageId,
            EnglishName = "Catalog test language",
            NativeName = "Catalog test",
            IsRightToLeft = false
        };

        using var createResponse = await client.PostAsync(
            "/api/v1/Languages",
            createRequest, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);
        var afterCreate = await ReadSharedSnapshotAsync();
        Assert.Contains(afterCreate!, language => language.Id == languageId
            && language.EnglishName == "Catalog test language");

        var updateRequest = new UpdateLanguageRequest
        {
            EnglishName = "Updated catalog language",
            NativeName = "Updated catalog",
            IsRightToLeft = true
        };
        using var updateResponse = await client.PutAsync(
            $"/api/v1/Languages/{languageId}",
            updateRequest, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, updateResponse.StatusCode);
        Assert.Empty(await updateResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken));
        var afterUpdate = await ReadSharedSnapshotAsync();
        Assert.Contains(afterUpdate!, language => language.Id == languageId
            && language.EnglishName == "Updated catalog language"
            && language.NativeName == "Updated catalog"
            && language.IsRightToLeft);

        using var removeResponse = await client.DeleteAsync($"/api/v1/Languages/{languageId}", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, removeResponse.StatusCode);
        var afterRemove = await ReadSharedSnapshotAsync();
        Assert.DoesNotContain(afterRemove!, language => language.Id == languageId);
    }

    [Fact]
    public async Task Update_ReturnsNoContentAndPersistsLanguageChanges()
    {
        await EnsureLanguageAsync("QY", "Test language", "Test", isRightToLeft: false);
        var request = new UpdateLanguageRequest
        {
            EnglishName = "Updated language",
            NativeName = "Updated",
            IsRightToLeft = true
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Languages/QY", request, TestAuthenticationMode.User);

        var responseBody = await response.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);
        Assert.True(response.StatusCode == HttpStatusCode.NoContent,
            $"Expected Update to return 204 No Content but received {(int)response.StatusCode}: {responseBody}");
        Assert.Empty(responseBody);

        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Languages/QY", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);
        var language = await getResponse.Content.ReadFromJsonAsync<LanguageResponse>(TestContext.Current.CancellationToken);
        Assert.NotNull(language);
        Assert.Equal("Updated language", language.EnglishName);
        Assert.Equal("Updated", language.NativeName);
        Assert.True(language.IsRightToLeft);
    }

    [Fact]
    public async Task Remove_ReturnsNoContentAndSoftDeletesLanguage()
    {
        await EnsureLanguageAsync("QZ", "Test language", "Test", isRightToLeft: false);

        using var response = await _fixture.Client.DeleteAsync("/api/v1/Languages/QZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        using var getResponse = await _fixture.Client.GetAsync("/api/v1/Languages/QZ", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);

        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var deletedLanguage = await context.Languages.IgnoreQueryFilters().SingleAsync(language => language.Id == "QZ", TestContext.Current.CancellationToken);
        Assert.True(deletedLanguage.IsDeleted);
    }

    private async Task EnsureLanguageAsync(string id, string englishName, string nativeName, bool isRightToLeft)
    {
        await using var scope = _fixture.Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ReferenceDataContext>();
        var language = await context.Languages.IgnoreQueryFilters().SingleOrDefaultAsync(item => item.Id == id);
        if (language is null)
        {
            language = new Language
            {
                Id = id,
                CreatedDate = DateTime.UtcNow
            };
            context.Languages.Add(language);
        }

        language.EnglishName = englishName;
        language.NativeName = nativeName;
        language.IsRightToLeft = isRightToLeft;
        language.IsDeleted = false;
        await context.SaveChangesAsync();
    }
}
