using AutoMapper;
using CruxIT.Library.API.Controller;
using CruxSuits.Services.ReferenceDatas.Controllers;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework;
using CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern;
using CruxSuits.Services.ReferenceDatas.Services;
using CruxSuits.Shared.DTOs.ReferenceDatas.AdministrativeArea;
using CruxSuits.Services.Shared.Localization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace CruxSuits.Services.ReferenceDatas.Tests.UnitTests.Controllers;

public sealed class AdministrativeAreasControllerTests
{
    private readonly Mock<IAdministrativeAreaService> _service = new();

    // Contract check: verifies Exists returns the service result and forwards the ID and cancellation token.
    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Exists_ReturnsOkWithServiceResult(bool exists)
    {
        const string id = "TN-SF";
        using var cancellation = new CancellationTokenSource();
        _service.Setup(service => service.ExistsAsync(id, cancellation.Token)).ReturnsAsync(exists);

        var result = Assert.IsType<OkObjectResult>(await CreateController().Exists(id, cancellation.Token));

        Assert.Equal(exists, Assert.IsType<bool>(result.Value));
        _service.Verify(service => service.ExistsAsync(id, cancellation.Token), Times.Once);
    }

    private AdministrativeAreasController CreateController(ILanguageRequestResolver? resolver = null) => new(
        new ConfigurationBuilder().Build(),
        NullLogger<CxControllerBase<ReferenceDataContext, IReferenceDataUnitOfWork>>.Instance,
        Mock.Of<IReferenceDataUnitOfWork>(),
        Mock.Of<IMapper>(),
        _service.Object, resolver ?? Mock.Of<ILanguageRequestResolver>());

    // Contract check: verifies listing returns the service results;
    // A pass confirms the expected behavior;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetAll_ReturnsOk()
    {
        var resolver = new Mock<ILanguageRequestResolver>();
        var controller = CreateController(resolver.Object);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        resolver.Setup(value => value.ResolveAsync(controller.Request, CancellationToken.None)).ReturnsAsync("ar");
        var areas = new List<AdministrativeAreaResponse> { new() { Id = "TN-SF", Name = "صفاقس" } };
        _service.Setup(service => service.GetAllAsync("TN", "ar", CancellationToken.None)).ReturnsAsync(areas);

        var result = await controller.GetAll("TN", CancellationToken.None);

        resolver.Verify(value => value.ResolveAsync(controller.Request, CancellationToken.None), Times.Once);

        Assert.Same(areas, Assert.IsType<OkObjectResult>(result).Value);
    }

    // Contract check: verifies details forward the country and short area codes;
    // A pass confirms the expected behavior;
    // Failure signals a behavior regression.
    [Fact]
    public async Task GetByCode_ReturnsOk()
    {
        var area = new AdministrativeAreaDetailsResponse { Id = "TN-SF", Code = "SF" };
        _service.Setup(service => service.GetByCodeAsync("TN", "SF", CancellationToken.None)).ReturnsAsync(area);

        var result = await CreateController().GetByCode("TN", "SF", CancellationToken.None);

        Assert.Same(area, Assert.IsType<OkObjectResult>(result).Value);
    }

    // Contract check: verifies creation returns a location using the short code;
    // A pass confirms the expected behavior;
    // Failure signals a behavior regression.
    [Fact]
    public async Task Create_ReturnsCreatedAtAction()
    {
        var request = new AdministrativeAreaRequest { Code = "SF" };
        var area = new AdministrativeAreaDetailsResponse { Id = "TN-SF", Code = "SF", CountryId = "TN" };
        _service.Setup(service => service.CreateAsync("TN", request, CancellationToken.None)).ReturnsAsync(area);

        var result = Assert.IsType<CreatedAtActionResult>(await CreateController().Create("TN", request, CancellationToken.None));

        Assert.Equal(nameof(AdministrativeAreasController.GetByCode), result.ActionName);
        Assert.Equal("TN", result.RouteValues!["countryId"]);
        Assert.Equal("SF", result.RouteValues["areaCode"]);
        Assert.Same(area, result.Value);
    }

    // Contract check: verifies deletion returns no content and forwards cancellation;
    // A pass confirms the expected behavior;
    // Failure signals a behavior regression.
    [Fact]
    public async Task Delete_ReturnsNoContent()
    {
        using var cancellation = new CancellationTokenSource();

        Assert.IsType<NoContentResult>(await CreateController().Delete("TN", "SF", cancellation.Token));

        _service.Verify(service => service.RemoveAsync("TN", "SF", cancellation.Token), Times.Once);
    }
}
