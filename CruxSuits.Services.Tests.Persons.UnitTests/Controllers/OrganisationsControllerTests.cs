using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.Organisation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class OrganisationsControllerTests
{
    #region GetAll

    // Success case: verifies GetAll returns the organisations supplied by the service.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsOkWithOrganisations(bool empty)
    {
        var organisations = empty ? [] : new List<OrganisationResponse> { new() { Id = Guid.NewGuid() } };
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.GetAllAsync(CancellationToken.None)).ReturnsAsync(organisations);
        var controller = CreateController(service.Object);

        var result = await controller.GetAll(CancellationToken.None);

        Assert.Same(organisations, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(value => value.GetAllAsync(CancellationToken.None), Times.Once);
    }

    // Contract check: verifies GetAll declares its successful response.
    [Fact]
    public void GetAll_DeclaresOkResponse()
    {
        var method = typeof(OrganisationsController).GetMethod(nameof(OrganisationsController.GetAll));

        Assert.NotNull(method);
        Assert.Contains(method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), true)
                .Cast<ProducesResponseTypeAttribute>(),
            attribute => attribute.StatusCode == StatusCodes.Status200OK);
    }

    #endregion

    #region GetById

    // Success case: verifies GetById returns the organisation supplied by the service.
    [Fact]
    public async Task GetById_ReturnsOkWithOrganisation()
    {
        var id = Guid.NewGuid();
        var organisation = new OrganisationResponse { Id = id, DisplayName = "Northwind Group" };
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.GetByIdAsync(id, CancellationToken.None)).ReturnsAsync(organisation);
        var controller = CreateController(service.Object);

        var result = await controller.GetById(id, CancellationToken.None);

        Assert.Same(organisation, Assert.IsType<OkObjectResult>(result).Value);
        service.Verify(value => value.GetByIdAsync(id, CancellationToken.None), Times.Once);
    }

    // Failure case: verifies GetById propagates the service's not-found exception.
    [Fact]
    public async Task GetById_PropagatesServiceNotFound()
    {
        var id = Guid.NewGuid();
        var exception = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.GetByIdAsync(id, CancellationToken.None)).ThrowsAsync(exception);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.GetById(id, CancellationToken.None));

        Assert.Same(exception, actual);
        service.Verify(value => value.GetByIdAsync(id, CancellationToken.None), Times.Once);
    }

    // Contract check: verifies GetById declares success and not-found responses.
    [Fact]
    public void GetById_DeclaresOkAndNotFoundResponses()
    {
        var method = typeof(OrganisationsController).GetMethod(nameof(OrganisationsController.GetById));

        Assert.NotNull(method);
        var responses = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), true)
            .Cast<ProducesResponseTypeAttribute>().ToArray();
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status200OK);
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status404NotFound);
    }

    #endregion

    #region Create

    // Success case: verifies Create returns a created response linked to the new organisation.
    [Fact]
    public async Task Create_ReturnsCreatedWithOrganisation()
    {
        var id = Guid.NewGuid();
        var request = new OrganisationRequest { DisplayName = "Northwind Group", AlternateName = "Northwind", OrganisationTypeId = 1 };
        var response = new OrganisationResponse { Id = id, DisplayName = request.DisplayName };
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.CreateAsync(request, CancellationToken.None)).ReturnsAsync(response);
        var controller = CreateController(service.Object);

        var result = await controller.Create(request, CancellationToken.None);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(OrganisationsController.GetById), created.ActionName);
        Assert.Equal(id, created.RouteValues!["id"]);
        Assert.Same(response, created.Value);
        service.Verify(value => value.CreateAsync(request, CancellationToken.None), Times.Once);
    }

    // Failure case: verifies Create propagates bad-request validation failures.
    [Fact]
    public async Task Create_WhenRequestIsInvalid_PropagatesBadRequest()
    {
        var request = new OrganisationRequest { DisplayName = string.Empty, OrganisationTypeId = 1 };
        var exception = new CxException(CxHttpStatusCode.BadRequest);
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.CreateAsync(request, CancellationToken.None)).ThrowsAsync(exception);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Create(request, CancellationToken.None));

        Assert.Same(exception, actual);
        service.Verify(value => value.CreateAsync(request, CancellationToken.None), Times.Once);
    }

    // Contract check: verifies Create declares the created response type.
    [Fact]
    public void Create_DeclaresCreatedResponse()
    {
        var method = typeof(OrganisationsController).GetMethod(nameof(OrganisationsController.Create));

        Assert.NotNull(method);
        Assert.Contains(method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), true)
                .Cast<ProducesResponseTypeAttribute>(),
            attribute => attribute.StatusCode == StatusCodes.Status201Created
                && attribute.Type == typeof(OrganisationResponse));
    }

    #endregion

    #region Update

    // Success case: verifies Update returns no content after the service completes.
    [Fact]
    public async Task Update_ReturnsNoContentAfterCallingService()
    {
        var id = Guid.NewGuid();
        var request = new UpdateOrganisationRequest { DisplayName = "Northwind International", AlternateName = "Northwind", OrganisationTypeId = 1 };
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.UpdateAsync(id, request, CancellationToken.None))
            .ReturnsAsync(new OrganisationResponse { Id = id, DisplayName = request.DisplayName });
        var controller = CreateController(service.Object);

        var result = await controller.Update(id, request, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        service.Verify(value => value.UpdateAsync(id, request, CancellationToken.None), Times.Once);
    }

    // Failure case: verifies Update propagates bad-request validation failures.
    [Fact]
    public async Task Update_WhenRequestIsInvalid_PropagatesBadRequest()
    {
        var id = Guid.NewGuid();
        var request = new UpdateOrganisationRequest { DisplayName = string.Empty, OrganisationTypeId = 1 };
        var exception = new CxException(CxHttpStatusCode.BadRequest);
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.UpdateAsync(id, request, CancellationToken.None)).ThrowsAsync(exception);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Update(id, request, CancellationToken.None));

        Assert.Same(exception, actual);
    }

    // Failure case: verifies Update propagates not found for an unknown organisation.
    [Fact]
    public async Task Update_WhenOrganisationIsMissing_PropagatesNotFound()
    {
        var id = Guid.NewGuid();
        var request = new UpdateOrganisationRequest { DisplayName = "Northwind", OrganisationTypeId = 1 };
        var exception = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.UpdateAsync(id, request, CancellationToken.None)).ThrowsAsync(exception);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Update(id, request, CancellationToken.None));

        Assert.Same(exception, actual);
    }

    // Contract check: verifies Update declares its success and failure responses.
    [Fact]
    public void Update_DeclaresNoContentBadRequestAndNotFoundResponses()
    {
        var method = typeof(OrganisationsController).GetMethod(nameof(OrganisationsController.Update));

        Assert.NotNull(method);
        var responses = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), true)
            .Cast<ProducesResponseTypeAttribute>().ToArray();
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status204NoContent);
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status400BadRequest);
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status404NotFound);
    }

    #endregion

    #region Remove

    // Success case: verifies Remove returns no content after the service completes.
    [Fact]
    public async Task Remove_ReturnsNoContentAfterCallingService()
    {
        var id = Guid.NewGuid();
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.RemoveAsync(id, CancellationToken.None)).Returns(Task.CompletedTask);
        var controller = CreateController(service.Object);

        var result = await controller.Remove(id, CancellationToken.None);

        Assert.IsType<NoContentResult>(result);
        service.Verify(value => value.RemoveAsync(id, CancellationToken.None), Times.Once);
    }

    // Failure case: verifies Remove propagates not found for an unknown organisation.
    [Fact]
    public async Task Remove_WhenOrganisationIsMissing_PropagatesNotFound()
    {
        var id = Guid.NewGuid();
        var exception = new CxException(CxHttpStatusCode.NotFound);
        var service = new Mock<IOrganisationService>();
        service.Setup(value => value.RemoveAsync(id, CancellationToken.None)).ThrowsAsync(exception);
        var controller = CreateController(service.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Remove(id, CancellationToken.None));

        Assert.Same(exception, actual);
    }

    // Contract check: verifies Remove declares success and not-found responses.
    [Fact]
    public void Remove_DeclaresNoContentAndNotFoundResponses()
    {
        var method = typeof(OrganisationsController).GetMethod(nameof(OrganisationsController.Remove));

        Assert.NotNull(method);
        var responses = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), true)
            .Cast<ProducesResponseTypeAttribute>().ToArray();
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status204NoContent);
        Assert.Contains(responses, attribute => attribute.StatusCode == StatusCodes.Status404NotFound);
    }

    #endregion

    private static OrganisationsController CreateController(IOrganisationService service)
    {
        var controller = new OrganisationsController(
            new ConfigurationBuilder().Build(),
            NullLogger<CxControllerBase<PersonContext, IPersonUnitOfWork>>.Instance,
            Mock.Of<IPersonUnitOfWork>(),
            Mock.Of<IMapper>(),
            service);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }
}
