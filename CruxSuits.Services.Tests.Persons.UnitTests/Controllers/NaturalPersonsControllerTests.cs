using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Persons.Controllers;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework;
using CruxSuits.Services.Persons.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Persons.Services;
using CruxSuits.Shared.DTOs.Persons.NaturalPerson;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.Persons.Tests.UnitTests.Controllers;

public sealed class NaturalPersonsControllerTests
{
    #region GetAll

    // Success case: verifies GetAll returns the list supplied by the service;
    // A pass confirms the expected response for populated and empty lists;
    // Failure signals a behavior regression.
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task GetAll_ReturnsOkWithPeople(bool empty)
    {
        var personId = Guid.NewGuid();
        using var cancellation = new CancellationTokenSource();
        var people = new List<NaturalPersonResponse>();
        if (!empty)
            people.Add(new NaturalPersonResponse { Id = personId });

        var personService = new Mock<INaturalPersonService>();
        personService.Setup(service => service.GetAllAsync(cancellation.Token)).ReturnsAsync(people);
        var controller = CreateController(personService.Object);

        var result = await controller.GetAll(cancellation.Token);

        Assert.Same(people, Assert.IsType<OkObjectResult>(result).Value);
        personService.Verify(service => service.GetAllAsync(cancellation.Token), Times.Once);
    }

    // Contract check: verifies GetAll declares the expected responses;
    // A pass confirms the API metadata describes the response;
    // Failure means the declared contract is incomplete.
    [Fact]
    public void GetAll_DeclaresOkResponse()
    {
        var method = typeof(NaturalPersonsController).GetMethod(nameof(NaturalPersonsController.GetAll));

        Assert.NotNull(method);
        var responseTypes = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Cast<ProducesResponseTypeAttribute>()
            .ToArray();
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status200OK);
    }

    #endregion

    #region GetById

    // Success case: verifies GetById returns the person supplied by the service;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetById_ReturnsOkWithPerson()
    {
        var personId = Guid.NewGuid();
        using var cancellation = new CancellationTokenSource();
        var person = new NaturalPersonResponse { Id = personId };
        var personService = new Mock<INaturalPersonService>();
        personService.Setup(service => service.GetByIdAsync(personId, cancellation.Token)).ReturnsAsync(person);
        var controller = CreateController(personService.Object);

        var result = await controller.GetById(personId, cancellation.Token);

        Assert.Same(person, Assert.IsType<OkObjectResult>(result).Value);
        personService.Verify(service => service.GetByIdAsync(personId, cancellation.Token), Times.Once);
    }

    // Failure case: verifies GetById propagates the service's not-found exception;
    // A pass confirms the missing case is handled;
    // Failure means the exception was mishandled.
    [Fact]
    public async Task GetById_PropagatesServiceNotFound()
    {
        var personId = Guid.NewGuid();
        using var cancellation = new CancellationTokenSource();
        var exception = new CxException(CxHttpStatusCode.NotFound);
        var personService = new Mock<INaturalPersonService>();
        personService.Setup(service => service.GetByIdAsync(personId, cancellation.Token)).ThrowsAsync(exception);
        var controller = CreateController(personService.Object);

        var actual = await Assert.ThrowsAsync<CxException>(
            () => controller.GetById(personId, cancellation.Token));

        Assert.Same(exception, actual);
        personService.Verify(service => service.GetByIdAsync(personId, cancellation.Token), Times.Once);
    }

    // Contract check: verifies GetById declares the expected responses;
    // A pass confirms the API metadata describes the response;
    // Failure means the declared contract is incomplete.
    [Fact]
    public void GetById_DeclaresOkAndNotFoundResponses()
    {
        var method = typeof(NaturalPersonsController).GetMethod(nameof(NaturalPersonsController.GetById));

        Assert.NotNull(method);
        var responseTypes = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Cast<ProducesResponseTypeAttribute>()
            .ToArray();
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status200OK);
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status404NotFound);
    }

    #endregion

    #region Create

    // Success case: verifies Create returns created at person details;
    // A pass confirms the response identifies the new person;
    // Failure signals a behavior regression.
    [Fact]
    public async Task Create_ReturnsCreatedWithPerson()
    {
        var personId = Guid.NewGuid();
        using var cancellation = new CancellationTokenSource();
        var request = new NaturalPersonRequest { FirstName = "Anne-Marie", LastName = "O'Neil" };
        var response = new NaturalPersonResponse { Id = personId, FirstName = request.FirstName, LastName = request.LastName };
        var personService = new Mock<INaturalPersonService>();
        personService.Setup(service => service.CreateAsync(request, cancellation.Token)).ReturnsAsync(response);
        var controller = CreateController(personService.Object);

        var result = await controller.Create(request, cancellation.Token);

        var created = Assert.IsType<CreatedAtActionResult>(result);
        Assert.Equal(nameof(NaturalPersonsController.GetById), created.ActionName);
        Assert.Equal(personId, created.RouteValues!["id"]);
        Assert.Same(response, created.Value);
        personService.Verify(service => service.CreateAsync(request, cancellation.Token), Times.Once);
    }

    // Failure case: verifies Create propagates the service's bad-request exception;
    // A pass confirms invalid data is rejected;
    // Failure means the exception was mishandled.
    [Fact]
    public async Task Create_WhenRequestValidationFails_PropagatesBadRequestException()
    {
        using var cancellation = new CancellationTokenSource();
        var request = new NaturalPersonRequest { FirstName = "Al1ce", LastName = "Martin" };
        var personService = new Mock<INaturalPersonService>();
        var exception = new CxException(CxHttpStatusCode.BadRequest);
        personService.Setup(service => service.CreateAsync(request, cancellation.Token)).ThrowsAsync(exception);
        var controller = CreateController(personService.Object);

        var actual = await Assert.ThrowsAsync<CxException>(() => controller.Create(request, cancellation.Token));

        Assert.Same(exception, actual);
        personService.Verify(service => service.CreateAsync(request, cancellation.Token), Times.Once);
    }

    // Contract check: verifies Create declares the expected responses;
    // A pass confirms the API metadata describes the response;
    // Failure means the declared contract is incomplete.
    [Fact]
    public void Create_DeclaresCreatedResponse()
    {
        var method = typeof(NaturalPersonsController).GetMethod(nameof(NaturalPersonsController.Create));

        Assert.NotNull(method);
        var responseTypes = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Cast<ProducesResponseTypeAttribute>()
            .ToArray();
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status201Created && attribute.Type == typeof(NaturalPersonResponse));
    }

    #endregion

    #region Update

    // Success case: verifies Update returns no content after the service completes;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task Update_ReturnsNoContentAfterCallingService()
    {
        var personId = Guid.NewGuid();
        using var cancellation = new CancellationTokenSource();
        var request = new UpdateNaturalPersonRequest { FirstName = "Emma", LastName = "Bernard" };
        var personService = new Mock<INaturalPersonService>();
        personService.Setup(service => service.UpdateAsync(personId, request, cancellation.Token))
            .ReturnsAsync(new NaturalPersonResponse { Id = personId });
        var controller = CreateController(personService.Object);

        var result = await controller.Update(personId, request, cancellation.Token);

        Assert.IsType<NoContentResult>(result);
        personService.Verify(service => service.UpdateAsync(personId, request, cancellation.Token), Times.Once);
    }

    // Contract check: verifies Update declares the expected responses;
    // A pass confirms the API metadata describes the response;
    // Failure means the declared contract is incomplete.
    [Fact]
    public void Update_DeclaresNoContentAndNotFoundResponses()
    {
        var method = typeof(NaturalPersonsController).GetMethod(nameof(NaturalPersonsController.Update));

        Assert.NotNull(method);
        var responseTypes = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Cast<ProducesResponseTypeAttribute>()
            .ToArray();
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status204NoContent);
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status404NotFound);
    }

    #endregion

    #region Remove

    // Success case: verifies Remove returns no content after the service completes;
    // A pass confirms the expected result;
    // Failure signals a behavior regression.
    [Fact]
    public async Task Remove_ReturnsNoContentAfterCallingService()
    {
        var personId = Guid.NewGuid();
        using var cancellation = new CancellationTokenSource();
        var personService = new Mock<INaturalPersonService>();
        personService.Setup(service => service.RemoveAsync(personId, cancellation.Token)).Returns(Task.CompletedTask);
        var controller = CreateController(personService.Object);

        var result = await controller.Remove(personId, cancellation.Token);

        Assert.IsType<NoContentResult>(result);
        personService.Verify(service => service.RemoveAsync(personId, cancellation.Token), Times.Once);
    }

    // Contract check: verifies Remove declares the expected responses;
    // A pass confirms the API metadata describes the response;
    // Failure means the declared contract is incomplete.
    [Fact]
    public void Remove_DeclaresNoContentAndNotFoundResponses()
    {
        var method = typeof(NaturalPersonsController).GetMethod(nameof(NaturalPersonsController.Remove));

        Assert.NotNull(method);
        var responseTypes = method.GetCustomAttributes(typeof(ProducesResponseTypeAttribute), inherit: true)
            .Cast<ProducesResponseTypeAttribute>()
            .ToArray();
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status204NoContent);
        Assert.Contains(responseTypes, attribute => attribute.StatusCode == StatusCodes.Status404NotFound);
    }

    #endregion

    private static NaturalPersonsController CreateController(INaturalPersonService personService)
    {
        var controller = new NaturalPersonsController(
            new ConfigurationBuilder().Build(),
            NullLogger<CxControllerBase<PersonContext, IPersonUnitOfWork>>.Instance,
            Mock.Of<IPersonUnitOfWork>(),
            Mock.Of<IMapper>(),
            personService);
        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };
        return controller;
    }
}
