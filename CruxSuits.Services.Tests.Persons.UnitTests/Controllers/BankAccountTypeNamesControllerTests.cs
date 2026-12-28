using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.BankAccountTypeName;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class BankAccountTypeNamesControllerTests
{
    private readonly Mock<IBankAccountTypeNameService> _service = new();
    private readonly BankAccountTypeNamesController _controller;

    public BankAccountTypeNamesControllerTests()
    {
        _controller = new BankAccountTypeNamesController(Mock.Of<IPersonUnitOfWork>(), _service.Object);
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithNames()
    {
        var token = TestContext.Current.CancellationToken;
        var names = new List<BankAccountTypeNameResponse>
        {
            new() { BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" },
            new() { BankAccountTypeId = 4, LanguageId = "fr", Name = "Compte courant" }
        };
        _service.Setup(service => service.GetAllAsync(4, token)).ReturnsAsync(names);

        var result = await _controller.GetAll(4, token);

        Assert.Same(names, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetAllAsync(4, token), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithName()
    {
        var token = TestContext.Current.CancellationToken;
        var name = new BankAccountTypeNameResponse { BankAccountTypeId = 4, LanguageId = "fr", Name = "Compte courant" };
        _service.Setup(service => service.GetByIdAsync(4, "fr", token)).ReturnsAsync(name);

        var result = await _controller.GetById(4, "fr", token);

        Assert.Same(name, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetByIdAsync(4, "fr", token), Times.Once);
    }

    [Fact]
    public async Task Create_ReturnsCreatedWithNameAndRoute()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeNameRequest { LanguageId = "en", Name = "Checking" };
        var name = new BankAccountTypeNameResponse { BankAccountTypeId = 4, LanguageId = "en", Name = "Checking" };
        _service.Setup(service => service.CreateAsync(4, request, token)).ReturnsAsync(name);

        var result = Assert.IsType<CreatedAtActionResult>(await _controller.Create(4, request, token));

        Assert.Equal(nameof(BankAccountTypeNamesController.GetById), result.ActionName);
        Assert.Equal(4, result.RouteValues!["bankAccountTypeId"]);
        Assert.Equal("en", result.RouteValues["languageId"]);
        Assert.Same(name, result.Value);
        _service.Verify(service => service.CreateAsync(4, request, token), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsNoContent()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new UpdateBankAccountTypeNameRequest { Name = "Checking account" };
        _service.Setup(service => service.UpdateAsync(4, "en", request, token)).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await _controller.Update(4, "en", request, token));
        _service.Verify(service => service.UpdateAsync(4, "en", request, token), Times.Once);
    }

    [Fact]
    public async Task Remove_ReturnsNoContent()
    {
        var token = TestContext.Current.CancellationToken;
        _service.Setup(service => service.RemoveAsync(4, "en", token)).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await _controller.Remove(4, "en", token));
        _service.Verify(service => service.RemoveAsync(4, "en", token), Times.Once);
    }

    [Theory]
    [InlineData(CxHttpStatusCode.BadRequest)]
    [InlineData(CxHttpStatusCode.Conflict)]
    [InlineData(CxHttpStatusCode.NotFound)]
    public async Task Create_WhenServiceRejects_PropagatesException(CxHttpStatusCode status)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeNameRequest { LanguageId = "en", Name = "Checking" };
        var expected = new CxException(status);
        _service.Setup(service => service.CreateAsync(4, request, token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.Create(4, request, token)));
    }

    [Fact]
    public async Task GetById_WhenNameIsMissing_PropagatesException()
    {
        var token = TestContext.Current.CancellationToken;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        _service.Setup(service => service.GetByIdAsync(4, "fr", token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.GetById(4, "fr", token)));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task UpdateOrRemove_WhenNameIsMissing_PropagatesException(bool remove)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new UpdateBankAccountTypeNameRequest { Name = "Checking account" };
        var expected = new CxException(CxHttpStatusCode.NotFound);
        _service.Setup(service => service.UpdateAsync(4, "en", request, token)).ThrowsAsync(expected);
        _service.Setup(service => service.RemoveAsync(4, "en", token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => remove
            ? _controller.Remove(4, "en", token)
            : _controller.Update(4, "en", request, token)));
    }
}
