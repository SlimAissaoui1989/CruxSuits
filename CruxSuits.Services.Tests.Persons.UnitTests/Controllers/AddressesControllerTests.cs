using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.Localization;
using Microsoft.AspNetCore.Http;
using CruxSuits.Shared.DTOs.Persons.Address;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class AddressesControllerTests
{
    #region GetAll

    // Success case: verifies the response and forwards the owner and request to the service.
    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task GetAll_ReturnsOkWithAddresses(string ownerType)
    {
        var ownerId = Guid.NewGuid();
        var response = new List<AddressResponse>();
        var service = new Mock<IAddressService>();
        service.Setup(value => value.GetAllAsync(ownerType, ownerId, "fr", CancellationToken.None)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.GetAll(ownerType, ownerId, CancellationToken.None);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(value => value.GetAllAsync(ownerType, ownerId, "fr", CancellationToken.None), Times.Once);
    }

    // Failure case: verifies the application's exception handler can receive the service error.
    [Fact]
    public async Task GetAll_PropagatesServiceNotFound()
    {
        const string ownerType = "Persons";
        var ownerId = Guid.NewGuid();
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressService>();
        service.Setup(value => value.GetAllAsync(ownerType, ownerId, "fr", CancellationToken.None)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() =>
            controller.GetAll(ownerType, ownerId, CancellationToken.None));

        Assert.Same(expected, actual);
    }

    #endregion

    #region GetById

    // Success case: verifies the response and forwards the owner and request to the service.
    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task GetById_ReturnsOkWithAddress(string ownerType)
    {
        var ownerId = Guid.NewGuid();
        const int addressId = 12;
        var response = new AddressResponse { Id = addressId };
        var service = new Mock<IAddressService>();
        service.Setup(value => value.GetByIdAsync(ownerType, ownerId, addressId, "fr", CancellationToken.None)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.GetById(ownerType, ownerId, addressId, CancellationToken.None);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(value => value.GetByIdAsync(ownerType, ownerId, addressId, "fr", CancellationToken.None), Times.Once);
    }

    // Failure case: verifies the application's exception handler can receive the service error.
    [Fact]
    public async Task GetById_PropagatesServiceNotFound()
    {
        const string ownerType = "Persons";
        var ownerId = Guid.NewGuid();
        const int addressId = 12;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressService>();
        service.Setup(value => value.GetByIdAsync(ownerType, ownerId, addressId, "fr", CancellationToken.None)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() =>
            controller.GetById(ownerType, ownerId, addressId, CancellationToken.None));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Create

    // Success case: verifies the response and forwards the owner and request to the service.
    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task Create_ReturnsCreatedWithNestedLocation(string ownerType)
    {
        var ownerId = Guid.NewGuid();
        var request = new AddressRequest();
        var response = new AddressResponse { Id = 12 };
        var service = new Mock<IAddressService>();
        service.Setup(value => value.CreateAsync(ownerType, ownerId, request, "fr", CancellationToken.None)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.Create(ownerType, ownerId, request, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Same(response, created.Value);
        Assert.Equal(nameof(AddressesController.GetById), created.ActionName);
        Assert.Equal(ownerType, created.RouteValues!["personBaseType"]);
        Assert.Equal(ownerId, created.RouteValues["personBaseId"]);
        Assert.Equal(response.Id, created.RouteValues["addressId"]);
        service.Verify(value => value.CreateAsync(ownerType, ownerId, request, "fr", CancellationToken.None), Times.Once);
    }

    // Failure case: verifies the application's exception handler can receive the service error.
    [Fact]
    public async Task Create_PropagatesServiceNotFound()
    {
        const string ownerType = "Persons";
        var ownerId = Guid.NewGuid();
        var request = new AddressRequest();
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressService>();
        service.Setup(value => value.CreateAsync(ownerType, ownerId, request, "fr", CancellationToken.None)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() =>
            controller.Create(ownerType, ownerId, request, CancellationToken.None));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Update

    // Success case: verifies the response and forwards the owner and request to the service.
    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task Update_ReturnsNoContent(string ownerType)
    {
        var ownerId = Guid.NewGuid();
        const int addressId = 12;
        var request = new UpdateAddressRequest();
        var service = new Mock<IAddressService>();
        service.Setup(value => value.UpdateAsync(ownerType, ownerId, addressId, request, CancellationToken.None)).Returns(Task.CompletedTask);
        var controller = CreateController(service.Object);

        var result = await controller.Update(ownerType, ownerId, addressId, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        service.Verify(value => value.UpdateAsync(ownerType, ownerId, addressId, request, CancellationToken.None), Times.Once);
    }

    // Failure case: verifies the application's exception handler can receive the service error.
    [Fact]
    public async Task Update_PropagatesServiceNotFound()
    {
        const string ownerType = "Persons";
        var ownerId = Guid.NewGuid();
        const int addressId = 12;
        var request = new UpdateAddressRequest();
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressService>();
        service.Setup(value => value.UpdateAsync(ownerType, ownerId, addressId, request, CancellationToken.None)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() =>
            controller.Update(ownerType, ownerId, addressId, request, CancellationToken.None));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Remove

    // Success case: verifies the response and forwards the owner and request to the service.
    [Theory]
    [InlineData("Persons")]
    [InlineData("Organisations")]
    public async Task Remove_ReturnsNoContent(string ownerType)
    {
        var ownerId = Guid.NewGuid();
        const int addressId = 12;
        var service = new Mock<IAddressService>();
        service.Setup(value => value.RemoveAsync(ownerType, ownerId, addressId, CancellationToken.None)).Returns(Task.CompletedTask);
        var controller = CreateController(service.Object);

        var result = await controller.Remove(ownerType, ownerId, addressId, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        service.Verify(value => value.RemoveAsync(ownerType, ownerId, addressId, CancellationToken.None), Times.Once);
    }

    // Failure case: verifies the application's exception handler can receive the service error.
    [Fact]
    public async Task Remove_PropagatesServiceNotFound()
    {
        const string ownerType = "Persons";
        var ownerId = Guid.NewGuid();
        const int addressId = 12;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressService>();
        service.Setup(value => value.RemoveAsync(ownerType, ownerId, addressId, CancellationToken.None)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() =>
            controller.Remove(ownerType, ownerId, addressId, CancellationToken.None));

        Assert.Same(expected, actual);
    }

    #endregion

    private static AddressesController CreateController(IAddressService service)
    {
        var context = new DefaultHttpContext();
        context.Request.Headers.AcceptLanguage = "fr";
        var resolver = new Mock<ILanguageRequestResolver>();
        resolver.Setup(value => value.ResolveAsync(context.Request, CancellationToken.None)).ReturnsAsync("fr");
        return new AddressesController(new ConfigurationBuilder().Build(),
            NullLogger<CxControllerBase<PersonContext, IPersonUnitOfWork>>.Instance,
            Mock.Of<IPersonUnitOfWork>(), Mock.Of<IMapper>(), service, resolver.Object)
        { ControllerContext = new ControllerContext { HttpContext = context } };
    }
}
