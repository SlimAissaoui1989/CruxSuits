using CruxSuits.Services.Files.Controllers;
using CruxSuits.Services.Files.DTOs;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Files.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace CruxSuits.Services.Files.Tests.UnitTests.Controllers;

public sealed class FileControllerTests
{
    MemoryStream _stream = new MemoryStream([1, 2, 3]);

    private static FilesController CreatePublicController(IUploadedFileService service)
    {
        var controller = new FilesController(
            Mock.Of<IFilesUnitOfWork>(),
            service);
        controller.ControllerContext = new ControllerContext { HttpContext = new DefaultHttpContext() };
        return controller;
    }

    // Contract check: verifies that preview returns the original stream with inline and nosniff headers;
    // A pass confirms supported content can be displayed inline;
    // Failure means the stream, content type, or response headers changed.
    [Fact]
    public async Task PublicPreview_ReturnsInlineStreamForVisualizableContent()
    {
        var service = new Mock<IUploadedFileService>();
        service.Setup(fileService => fileService.DownloadAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FileDownloadResult(_stream, "image/jpeg", "photo.jpg"));
        var controller = CreatePublicController(service.Object);

        var result = await controller.Preview(Guid.NewGuid(), CancellationToken.None);

        var fileResult = Assert.IsType<FileStreamResult>(result);
        Assert.Equal("image/jpeg", fileResult.ContentType);
        Assert.Same(_stream, fileResult.FileStream);
        Assert.Equal("inline", controller.Response.Headers["Content-Disposition"]);
        Assert.Equal("nosniff", controller.Response.Headers["X-Content-Type-Options"]);
    }

    // Failure case: verifies that preview rejects unsupported content and disposes its stream;
    // A pass confirms the action returns HTTP 415 and releases the stream;
    // Failure means the wrong status was returned or the stream stayed open.
    [Fact]
    public async Task PublicPreview_ReturnsUnsupportedMediaTypeForNonVisualizableContent()
    {
        var service = new Mock<IUploadedFileService>();
        service.Setup(fileService => fileService.DownloadAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FileDownloadResult(_stream, "application/octet-stream", "archive.bin"));
        var controller = CreatePublicController(service.Object);

        var result = await controller.Preview(Guid.NewGuid(), CancellationToken.None);

        var statusResult = Assert.IsType<ObjectResult>(result);
        Assert.Equal(StatusCodes.Status415UnsupportedMediaType, statusResult.StatusCode);
        Assert.False(_stream.CanRead);
    }

    // Contract check: verifies that public preview declares anonymous access;
    // A pass confirms the action has the AllowAnonymous attribute;
    // Failure means the action no longer declares anonymous access.
    [Fact]
    public void PublicPreview_AllowsAnonymousAccess()
    {
        var method = typeof(FilesController).GetMethod(nameof(FilesController.Preview));

        Assert.NotNull(method);
        Assert.NotNull(method.GetCustomAttributes(typeof(AllowAnonymousAttribute), inherit: true).SingleOrDefault());
    }

    // Contract check: verifies that each protected action declares the ServiceToService policy;
    // A pass confirms the action has exactly one authorization attribute with that policy;
    // Failure means the expected authorization policy is missing, duplicated, or different.
    [Theory]
    [InlineData(nameof(FilesController.Upload))]
    [InlineData(nameof(FilesController.Update))]
    [InlineData(nameof(FilesController.Remove))]
    [InlineData(nameof(FilesController.DownloadPrivate))]
    [InlineData(nameof(FilesController.PreviewPrivate))]
    public void ProtectedFileActions_RequireServiceToServicePolicy(string actionName)
    {
        var method = typeof(FilesController).GetMethod(actionName);
        Assert.NotNull(method);
        var authorization = Assert.Single(method.GetCustomAttributes(typeof(AuthorizeAttribute), inherit: true)
            .Cast<AuthorizeAttribute>());
        Assert.Equal("ServiceToService", authorization.Policy);
    }

    // Contract check: verifies that private preview calls the private download method;
    // A pass confirms the action returns a stream using only the private download path;
    // Failure means the wrong service method was called or the action did not return a stream.
    [Fact]
    public async Task PrivatePreview_UsesPrivateFileServiceMethod()
    {
        var service = new Mock<IUploadedFileService>();
        service.Setup(fileService => fileService.DownloadPrivateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new FileDownloadResult(_stream, "image/png", "private.png"));
        var controller = CreatePublicController(service.Object);

        var result = await controller.PreviewPrivate(Guid.NewGuid(), CancellationToken.None);

        Assert.IsType<FileStreamResult>(result);
        service.Verify(fileService => fileService.DownloadPrivateAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Once);
        service.Verify(fileService => fileService.DownloadAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()), Times.Never);
    }

}
