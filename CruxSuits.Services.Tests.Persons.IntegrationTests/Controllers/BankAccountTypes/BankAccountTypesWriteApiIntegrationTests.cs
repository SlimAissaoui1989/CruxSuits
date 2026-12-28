using System.Net;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using CruxSuits.Tests.Shared;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.IntegrationTests.Controllers.BankAccountTypes;

public sealed class BankAccountTypesWriteApiIntegrationTests(PersonsIntegrationFixture fixture)
{
    private const string Url = "/api/v1/BankAccountTypes";

    [Fact]
    public async Task Create_ReturnsBadRequestWhenNoOwnerIsAllowed()
    {
        using var response = await fixture.Client.PostAsync(Url, new BankAccountTypeRequest(), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_ReturnsBadRequestWhenNoOwnerIsAllowed()
    {
        using var response = await fixture.Client.PutAsync($"{Url}/{fixture.SharedBankAccountTypeId}",
            new BankAccountTypeRequest(), TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateAndRemove_ReturnNotFoundForUnknownOrDeletedType(bool deleted)
    {
        var id = deleted ? fixture.DeletedBankAccountTypeId : int.MaxValue;
        using var update = await fixture.Client.PutAsync($"{Url}/{id}",
            new BankAccountTypeRequest { IsNaturalPersonBankAccountType = true }, TestAuthenticationMode.User);
        using var remove = await fixture.Client.DeleteAsync($"{Url}/{id}", TestAuthenticationMode.User);
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, remove.StatusCode);
    }
}
