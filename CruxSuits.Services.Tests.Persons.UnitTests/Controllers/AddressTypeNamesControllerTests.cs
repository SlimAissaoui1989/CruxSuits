using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.AddressTypeName;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class AddressTypeNamesControllerTests
{
    private const int AddressTypeId = 4;
    private const string LanguageId = "fr";
    private readonly Mock<IAddressTypeNameService> _service = new();
    private readonly AddressTypeNamesController _controller;

    public AddressTypeNamesControllerTests()
    {
        _controller = new AddressTypeNamesController(Mock.Of<IPersonUnitOfWork>(), _service.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOkWithNames()
    {
        var token = TestContext.Current.CancellationToken;
        var names = new List<AddressTypeNameResponse>
        {
            new() { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = "Domicile" }
        };
        _service.Setup(service => service.GetAllAsync(AddressTypeId, token)).ReturnsAsync(names);

        var result = await _controller.GetAll(AddressTypeId, token);

        Assert.Same(names, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetAllAsync(AddressTypeId, token), Times.Once);
    }

    [Fact]
    public async Task GetById_ReturnsOkWithName()
    {
        var token = TestContext.Current.CancellationToken;
        var name = new AddressTypeNameResponse { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = "Domicile" };
        _service.Setup(service => service.GetByIdAsync(AddressTypeId, LanguageId, token)).ReturnsAsync(name);

        var result = await _controller.GetById(AddressTypeId, LanguageId, token);

        Assert.Same(name, Assert.IsType<OkObjectResult>(result).Value);
        _service.Verify(service => service.GetByIdAsync(AddressTypeId, LanguageId, token), Times.Once);
    }

    [Fact]
    public async Task Create_ReturnsCreatedWithName()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new AddressTypeNameRequest { LanguageId = LanguageId, Name = "Domicile" };
        var name = new AddressTypeNameResponse { AddressTypeId = AddressTypeId, LanguageId = LanguageId, Name = request.Name };
        _service.Setup(service => service.CreateAsync(AddressTypeId, request, token)).ReturnsAsync(name);

        var result = await _controller.Create(AddressTypeId, request, token);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(AddressTypeNamesController.GetById), created.ActionName);
        Assert.Equal(AddressTypeId, created.RouteValues!["addressTypeId"]);
        Assert.Equal(LanguageId, created.RouteValues["languageId"]);
        Assert.Same(name, created.Value);
        _service.Verify(service => service.CreateAsync(AddressTypeId, request, token), Times.Once);
    }

    [Fact]
    public async Task Update_ReturnsNoContent()
    {
        var token = TestContext.Current.CancellationToken;
        var request = new UpdateAddressTypeNameRequest { Name = "Home address" };
        _service.Setup(service => service.UpdateAsync(AddressTypeId, LanguageId, request, token)).Returns(Task.CompletedTask);

        var result = await _controller.Update(AddressTypeId, LanguageId, request, token);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(service => service.UpdateAsync(AddressTypeId, LanguageId, request, token), Times.Once);
    }

    [Fact]
    public async Task Remove_ReturnsNoContent()
    {
        var token = TestContext.Current.CancellationToken;
        _service.Setup(service => service.RemoveAsync(AddressTypeId, LanguageId, token)).Returns(Task.CompletedTask);

        var result = await _controller.Remove(AddressTypeId, LanguageId, token);

        Assert.IsType<NoContentResult>(result);
        _service.Verify(service => service.RemoveAsync(AddressTypeId, LanguageId, token), Times.Once);
    }

    [Theory]
    [InlineData(CxHttpStatusCode.BadRequest)]
    [InlineData(CxHttpStatusCode.NotFound)]
    [InlineData(CxHttpStatusCode.Conflict)]
    public async Task Create_WhenServiceRejectsRequest_PropagatesException(CxHttpStatusCode status)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new AddressTypeNameRequest { LanguageId = LanguageId, Name = "Domicile" };
        var expected = new CxException(status);
        _service.Setup(service => service.CreateAsync(AddressTypeId, request, token)).ThrowsAsync(expected);

        var actual = await Assert.ThrowsAsync<CxException>(() => _controller.Create(AddressTypeId, request, token));

        Assert.Same(expected, actual);
    }

    [Theory]
    [InlineData("GetById")]
    [InlineData("Update")]
    [InlineData("Remove")]
    public async Task Actions_WhenTranslationIsMissing_PropagateNotFound(string action)
    {
        var token = TestContext.Current.CancellationToken;
        var request = new UpdateAddressTypeNameRequest { Name = "Home address" };
        var expected = new CxException(CxHttpStatusCode.NotFound);
        _service.Setup(service => service.GetByIdAsync(AddressTypeId, LanguageId, token)).ThrowsAsync(expected);
        _service.Setup(service => service.UpdateAsync(AddressTypeId, LanguageId, request, token)).ThrowsAsync(expected);
        _service.Setup(service => service.RemoveAsync(AddressTypeId, LanguageId, token)).ThrowsAsync(expected);

        var actual = await Assert.ThrowsAsync<CxException>(async () =>
        {
            if (action == "GetById")
                await _controller.GetById(AddressTypeId, LanguageId, token);
            else if (action == "Update")
                await _controller.Update(AddressTypeId, LanguageId, request, token);
            else
                await _controller.Remove(AddressTypeId, LanguageId, token);
        });

        Assert.Same(expected, actual);
    }
}
