using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.BankAccount;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class BankAccountsControllerTests
{
    private readonly Mock<IBankAccountService> _service = new();
    private readonly BankAccountsController _controller;
    private readonly Guid _ownerId = Guid.Parse("b0f8fc39-052c-4eca-911c-f42313ee5d81");

    public BankAccountsControllerTests()
    {
        _controller = new BankAccountsController(Mock.Of<IPersonUnitOfWork>(), _service.Object);
    }

    #region GetAll

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task GetAll_ReturnsOkWithOwnerAccounts(string ownerType)
    {
        var token = CancellationToken.None;
        var accounts = new List<BankAccountResponse> { new() { Id = 4, BankName = "Example Bank" } };
        _service.Setup(service => service.GetAllAsync(ownerType, _ownerId, token)).ReturnsAsync(accounts);

        var result = await _controller.GetAll(ownerType, _ownerId, token);

        Assert.Same(accounts, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetAllAsync(ownerType, _ownerId, token), Times.Once);
    }

    #endregion

    #region GetById

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task GetById_ReturnsOkWithOwnedAccount(string ownerType)
    {
        var token = CancellationToken.None;
        var account = new BankAccountResponse { Id = 4, BankName = "Example Bank" };
        _service.Setup(service => service.GetByIdAsync(ownerType, _ownerId, 4, token)).ReturnsAsync(account);

        var result = await _controller.GetById(ownerType, _ownerId, 4, token);

        Assert.Same(account, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetByIdAsync(ownerType, _ownerId, 4, token), Times.Once);
    }

    [Fact]
    public async Task GetById_WhenAccountIsMissing_PropagatesException()
    {
        var token = CancellationToken.None;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        _service.Setup(service => service.GetByIdAsync("Persons", _ownerId, 4, token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.GetById("Persons", _ownerId, 4, token)));
    }

    #endregion

    #region Create

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task Create_ReturnsCreatedWithAccountAndRoute(string ownerType)
    {
        var token = CancellationToken.None;
        var request = new BankAccountRequest { BankName = "Example Bank", Iban = "FR123", CountryId = 1, BankAccountTypeId = 2 };
        var account = new BankAccountResponse { Id = 4, BankName = "Example Bank" };
        _service.Setup(service => service.CreateAsync(ownerType, _ownerId, request, token)).ReturnsAsync(account);

        var result = Assert.IsType<CreatedAtActionResult>(await _controller.Create(ownerType, _ownerId, request, token));

        Assert.Equal(nameof(BankAccountsController.GetById), result.ActionName);
        Assert.Equal(ownerType, result.RouteValues!["personBaseType"]);
        Assert.Equal(_ownerId, result.RouteValues["personBaseId"]);
        Assert.Equal(4, result.RouteValues["bankAccountId"]);
        Assert.Same(account, result.Value);
        _service.Verify(service => service.CreateAsync(ownerType, _ownerId, request, token), Times.Once);
    }

    [Theory]
    [InlineData(CxHttpStatusCode.BadRequest)]
    [InlineData(CxHttpStatusCode.NotFound)]
    public async Task Create_WhenServiceRejects_PropagatesException(CxHttpStatusCode status)
    {
        var token = CancellationToken.None;
        var request = new BankAccountRequest { BankAccountTypeId = 2 };
        var expected = new CxException(status);
        _service.Setup(service => service.CreateAsync("Persons", _ownerId, request, token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.Create("Persons", _ownerId, request, token)));
    }

    #endregion

    #region Update

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task Update_ReturnsNoContent(string ownerType)
    {
        var token = CancellationToken.None;
        var request = new BankAccountRequest { BankName = "Updated Bank", BankAccountTypeId = 2 };
        _service.Setup(service => service.UpdateAsync(ownerType, _ownerId, 4, request, token)).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await _controller.Update(ownerType, _ownerId, 4, request, token));
        _service.Verify(service => service.UpdateAsync(ownerType, _ownerId, 4, request, token), Times.Once);
    }

    [Fact]
    public async Task Update_WhenAccountIsMissing_PropagatesException()
    {
        var token = CancellationToken.None;
        var request = new BankAccountRequest { BankAccountTypeId = 2 };
        var expected = new CxException(CxHttpStatusCode.NotFound);
        _service.Setup(service => service.UpdateAsync("Persons", _ownerId, 4, request, token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.Update("Persons", _ownerId, 4, request, token)));
    }

    #endregion

    #region Remove

    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task Remove_ReturnsNoContent(string ownerType)
    {
        var token = CancellationToken.None;
        _service.Setup(service => service.RemoveAsync(ownerType, _ownerId, 4, token)).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await _controller.Remove(ownerType, _ownerId, 4, token));
        _service.Verify(service => service.RemoveAsync(ownerType, _ownerId, 4, token), Times.Once);
    }

    [Fact]
    public async Task Remove_WhenAccountIsMissing_PropagatesException()
    {
        var token = CancellationToken.None;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        _service.Setup(service => service.RemoveAsync("Organisations", _ownerId, 4, token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.Remove("Organisations", _ownerId, 4, token)));
    }

    #endregion
}
