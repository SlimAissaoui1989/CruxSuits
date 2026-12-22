using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Services.Shared.Cache.ReferenceDatas.Language;
using CruxSuits.Shared.DTOs.Persons.AddressType;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class AddressTypesControllerTests
{
    private const int AddressTypeId = 12;

    #region GetAll

    // Success case: verifies the owner filter and resolved language are forwarded to the service.
    [Theory]
    [InlineData(null, false)]
    [InlineData("Persons", false)]
    [InlineData("Organisations", false)]
    [InlineData("Persons", true)]
    public async Task GetAll_ReturnsOkWithAddressTypes(string? personBaseType, bool empty)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = empty ? new List<AddressTypeResponse>() : [new() { Id = AddressTypeId, Name = "Domicile" }];
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.GetAllAsync(personBaseType, "fr", cancellationToken)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.GetAll(personBaseType, cancellationToken);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(value => value.GetAllAsync(personBaseType, "fr", cancellationToken), Times.Once);
    }

    #endregion

    #region GetById

    // Success case: verifies the requested type and language are forwarded and returned as 200.
    [Fact]
    public async Task GetById_ReturnsOkWithAddressType()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var response = new AddressTypeResponse { Id = AddressTypeId, Name = "Domicile" };
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.GetByIdAsync(AddressTypeId, "fr", cancellationToken)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.GetById(AddressTypeId, cancellationToken);

        Assert.Same(response, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(value => value.GetByIdAsync(AddressTypeId, "fr", cancellationToken), Times.Once);
    }

    // Failure case: verifies an unknown address type is passed to the exception handler.
    [Fact]
    public async Task GetById_WhenMissing_PropagatesNotFound()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.GetByIdAsync(AddressTypeId, "fr", cancellationToken)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.GetById(AddressTypeId, cancellationToken));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Create

    // Success case: verifies the created response links to the new address type.
    [Fact]
    public async Task Create_ReturnsCreatedWithAddressType()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new AddressTypeRequest { IsNaturalPersonAddressType = true };
        var response = new AddressTypeResponse { Id = AddressTypeId, IsNaturalPersonAddressType = true };
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.CreateAsync(request, cancellationToken)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.Create(request, cancellationToken);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(AddressTypesController.GetById), created.ActionName);
        Assert.Equal(AddressTypeId, created.RouteValues!["id"]);
        Assert.Same(response, created.Value);
        service.Verify(value => value.CreateAsync(request, cancellationToken), Times.Once);
    }

    // Failure case: verifies invalid availability is passed to the exception handler.
    [Fact]
    public async Task Create_WhenInvalid_PropagatesBadRequest()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new AddressTypeRequest();
        var expected = new CxException(CxHttpStatusCode.BadRequest);
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.CreateAsync(request, cancellationToken)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Create(request, cancellationToken));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Update

    // Success case: verifies Update returns 204 after calling the service.
    [Fact]
    public async Task Update_ReturnsNoContent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new UpdateAddressTypeRequest { IsOrganisationAddressType = true };
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.UpdateAsync(AddressTypeId, request, cancellationToken)).Returns(Task.CompletedTask);
        var controller = CreateController(service.Object);

        var result = await controller.Update(AddressTypeId, request, cancellationToken);

        Assert.IsType<NoContentResult>(result);
        service.Verify(value => value.UpdateAsync(AddressTypeId, request, cancellationToken), Times.Once);
    }

    // Failure case: verifies service validation and not-found errors are propagated.
    [Theory]
    [InlineData(CxHttpStatusCode.BadRequest)]
    [InlineData(CxHttpStatusCode.NotFound)]
    public async Task Update_WhenServiceRejectsRequest_PropagatesException(CxHttpStatusCode status)
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var request = new UpdateAddressTypeRequest();
        var expected = new CxException(status);
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.UpdateAsync(AddressTypeId, request, cancellationToken)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Update(AddressTypeId, request, cancellationToken));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Remove

    // Success case: verifies Remove returns 204 after calling the service.
    [Fact]
    public async Task Remove_ReturnsNoContent()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.RemoveAsync(AddressTypeId, cancellationToken)).Returns(Task.CompletedTask);
        var controller = CreateController(service.Object);

        var result = await controller.Remove(AddressTypeId, cancellationToken);

        Assert.IsType<NoContentResult>(result);
        service.Verify(value => value.RemoveAsync(AddressTypeId, cancellationToken), Times.Once);
    }

    // Failure case: verifies Remove propagates not found for an unknown or deleted type.
    [Fact]
    public async Task Remove_WhenMissing_PropagatesNotFound()
    {
        var cancellationToken = TestContext.Current.CancellationToken;
        var expected = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IAddressTypeService>();
        service.Setup(value => value.RemoveAsync(AddressTypeId, cancellationToken)).ThrowsAsync(expected);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Remove(AddressTypeId, cancellationToken));

        Assert.Same(expected, actual);
    }

    #endregion

    #region Response contracts

    // Contract check: verifies each action advertises its expected HTTP response statuses.
    [Theory]
    [InlineData(nameof(AddressTypesController.GetAll), StatusCodes.Status200OK)]
    [InlineData(nameof(AddressTypesController.GetById), StatusCodes.Status200OK)]
    [InlineData(nameof(AddressTypesController.GetById), StatusCodes.Status404NotFound)]
    [InlineData(nameof(AddressTypesController.Create), StatusCodes.Status201Created)]
    [InlineData(nameof(AddressTypesController.Create), StatusCodes.Status400BadRequest)]
    [InlineData(nameof(AddressTypesController.Update), StatusCodes.Status204NoContent)]
    [InlineData(nameof(AddressTypesController.Update), StatusCodes.Status400BadRequest)]
    [InlineData(nameof(AddressTypesController.Update), StatusCodes.Status404NotFound)]
    [InlineData(nameof(AddressTypesController.Remove), StatusCodes.Status204NoContent)]
    [InlineData(nameof(AddressTypesController.Remove), StatusCodes.Status404NotFound)]
    public void Actions_DeclareExpectedResponseStatus(string actionName, int status)
    {
        var method = typeof(AddressTypesController).GetMethod(actionName);

        Assert.NotNull(method);
        Assert.Contains(method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), true)
            .Cast<ProducesResponseTypeAttribute>(), response => response.StatusCode == status);
    }

    #endregion

    private static AddressTypesController CreateController(IAddressTypeService service)
    {
        var context = new DefaultHttpContext();
        context.Request.Headers.AcceptLanguage = "fr";
        var resolver = new Mock<ILanguageRequestResolver>();
        resolver.Setup(value => value.ResolveAsync(context.Request, TestContext.Current.CancellationToken)).ReturnsAsync("fr");

        return new AddressTypesController(Mock.Of<IPersonUnitOfWork>(), service, resolver.Object)
        {
            ControllerContext = new ControllerContext { HttpContext = context }
        };
    }
}
