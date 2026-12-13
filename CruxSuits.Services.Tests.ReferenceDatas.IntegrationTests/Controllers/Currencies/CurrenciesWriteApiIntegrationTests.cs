using System.Net;
using CruxSuits.Shared.DTOs.ReferenceDatas.Currency;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers.Currencies;

public sealed class CurrenciesWriteApiIntegrationTests(ReferenceDataServiceIntegrationFixture fixture)
{
    private const string CurrenciesUrl = "/api/v1/Currencies";

    [Fact]
    public async Task Create_ReturnsConflictWhenCurrencyIdAlreadyExists()
    {
        var request = new CurrencyRequest { Id = "USD", NumericCode = "840", Symbol = "$", DecimalSeparator = '.', MinorUnit = 2 };

        using var response = await fixture.Client.PostAsync(CurrenciesUrl, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Create_ReturnsConflictWhenNumericCodeIsAlreadyAssigned()
    {
        var request = new CurrencyRequest { Id = "QX", NumericCode = "840", Symbol = "¤", DecimalSeparator = '.', MinorUnit = 2 };

        using var response = await fixture.Client.PostAsync(CurrenciesUrl, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Theory]
    [InlineData("QXYZ", "997", '.')]
    [InlineData("QX", "9977", '.')]
    [InlineData("QX", "997", ';')]
    public async Task Create_ReturnsBadRequestWhenCurrencyDataIsInvalid(string id, string numericCode, char separator)
    {
        var request = new CurrencyRequest
        {
            Id = id,
            NumericCode = numericCode,
            DecimalSeparator = separator
        };

        using var response = await fixture.Client.PostAsync(CurrenciesUrl, request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsNotFoundWhenCurrencyDoesNotExist()
    {
        var request = new UpdateCurrencyRequest { NumericCode = "997" };

        using var response = await fixture.Client.PutAsync("/api/v1/Currencies/ZZZ", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Theory]
    [InlineData("9977", '.')]
    [InlineData("997", ';')]
    public async Task Update_ReturnsBadRequestWhenCurrencyDataIsInvalid(string numericCode, char separator)
    {
        var request = new UpdateCurrencyRequest { NumericCode = numericCode, DecimalSeparator = separator };

        using var response = await fixture.Client.PutAsync("/api/v1/Currencies/USD", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsConflictWhenNumericCodeIsAssignedToAnotherCurrency()
    {
        var request = new UpdateCurrencyRequest { NumericCode = "788" };

        using var response = await fixture.Client.PutAsync("/api/v1/Currencies/USD", request, TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Remove_ReturnsNotFoundWhenCurrencyDoesNotExist()
    {
        using var response = await fixture.Client.DeleteAsync("/api/v1/Currencies/ZZZ", TestAuthenticationMode.User);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
