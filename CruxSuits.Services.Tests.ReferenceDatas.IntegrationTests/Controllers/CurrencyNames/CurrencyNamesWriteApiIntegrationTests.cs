using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using CruxSuits.Shared.DTOs.ReferenceDatas.CurrencyName;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.CurrencyNames;

public sealed class CurrencyNamesWriteApiIntegrationTests
{
    private readonly ReferenceDataServiceIntegrationFixture _fixture;

    public CurrencyNamesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture) => _fixture = fixture;

    private static readonly JsonSerializerOptions ApiJsonOptions = new() { PropertyNamingPolicy = null };

    [Theory]
    [InlineData("ZZZ", "en", HttpStatusCode.NotFound)]
    [InlineData("USD", "zz", HttpStatusCode.BadRequest)]
    public async Task Create_RejectsMissingCurrencyOrLanguage(string currencyId, string languageId, HttpStatusCode expectedStatus)
    {
        var request = new CurrencyNameRequest { LanguageId = languageId, Name = "Test Currency" };

        using var response = await _fixture.Client.PostAsync($"/api/v1/Currencies/{currencyId}/names", request, TestAuthenticationMode.User);

        Assert.Equal(expectedStatus, response.StatusCode);
    }
}
