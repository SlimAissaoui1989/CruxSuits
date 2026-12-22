using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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

public sealed class LanguagesWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public LanguagesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = null };

    [Fact]
    public async Task Create_ReturnsConflictWhenLanguageIdAlreadyExists()
    {
        var request = new LanguageRequest
        {
            Id = "en",
            EnglishName = "Duplicate English",
            NativeName = "Duplicate English",
            IsRightToLeft = false
        };

        using var response = await _fixture.Client.PostAsync("/api/v1/Languages", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenLanguageDoesNotExist()
    {
        var request = new UpdateLanguageRequest
        {
            EnglishName = "Updated language",
            NativeName = "Updated",
            IsRightToLeft = true
        };

        using var response = await _fixture.Client.PutAsync("/api/v1/Languages/ZZ", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenLanguageDoesNotExist()
    {
        using var response = await _fixture.Client.DeleteAsync("/api/v1/Languages/ZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
