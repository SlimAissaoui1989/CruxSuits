using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.Persons.BankAccountType;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class BankAccountTypesControllerTests
{
    private readonly Mock<IBankAccountTypeService> _service = new();
    private readonly BankAccountTypesController _controller;

    public BankAccountTypesControllerTests()
    {
        var context = new DefaultHttpContext();
        var resolver = new Mock<ILanguageRequestResolver>();
        resolver.Setup(value => value.ResolveAsync(context.Request, TestContext.Current.CancellationToken)).ReturnsAsync("fr");
        _controller = new BankAccountTypesController(Mock.Of<IPersonUnitOfWork>(), _service.Object, resolver.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = context }
        };
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithTypes()
    {
        var token = TestContext.Current.CancellationToken;
        var types = new List<BankAccountTypeResponse> { new() { Id = 4, IsNaturalPersonBankAccountType = true } };
        _service.Setup(service => service.GetAllAsync("Persons", "fr", token)).ReturnsAsync(types);

        var result = await _controller.GetAll("Persons", token);

        Assert.Same(types, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetAllAsync("Persons", "fr", token), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithType()
    {
        var token = TestContext.Current.CancellationToken;
        var type = new BankAccountTypeResponse { Id = 4 };
        _service.Setup(service => service.GetByIdAsync(4, "fr", token)).ReturnsAsync(type);

        var result = await _controller.GetById(4, token);

        Assert.Same(type, Assert.IsType<OkObjectResult>(result).Value);
    }

    [Fact]
    public async Task Create_ReturnsCreatedWithType()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeRequest { IsNaturalPersonBankAccountType = true };
        var type = new BankAccountTypeResponse { Id = 4, IsNaturalPersonBankAccountType = true };
        _service.Setup(service => service.CreateAsync(request, token)).ReturnsAsync(type);

        var result = Assert.IsType<CreatedAtActionResult>(await _controller.Create(request, token));

        Assert.Equal(nameof(BankAccountTypesController.GetById), result.ActionName);
        Assert.Equal(4, result.RouteValues!["id"]);
        Assert.Same(type, result.Value);
    }

    [Fact]
    public async Task Update_ReturnsNoContent()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeRequest { IsOrganisationBankAccountType = true };
        _service.Setup(service => service.UpdateAsync(4, request, token)).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await _controller.Update(4, request, token));
        _service.Verify(service => service.UpdateAsync(4, request, token), Times.Once);
    }

    [Fact]
    public async Task Remove_ReturnsNoContent()
    {
        var token = TestContext.Current.CancellationToken;
        _service.Setup(service => service.RemoveAsync(4, token)).Returns(Task.CompletedTask);

        Assert.IsType<NoContentResult>(await _controller.Remove(4, token));
        _service.Verify(service => service.RemoveAsync(4, token), Times.Once);
    }

    [Theory]
    [InlineData(CxHttpStatusCode.BadRequest)]
    [InlineData(CxHttpStatusCode.NotFound)]
    public async Task Update_WhenServiceRejects_PropagatesException(CxHttpStatusCode status)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new BankAccountTypeRequest();
        var expected = new CxException(status);
        _service.Setup(service => service.UpdateAsync(4, request, token)).ThrowsAsync(expected);

        Assert.Same(expected, await Assert.ThrowsAsync<CxException>(() => _controller.Update(4, request, token)));
    }
}
