using AutoMapper;
using CruxIT.Library.Exceptions;
using CruxSuits.Services.Files.DTOs;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Files.Services;
using CruxSuits.Shared.DTOs.Files;
using Microsoft.AspNetCore.Http;
using Moq;
using Xunit;

namespace CruxSuits.Services.Files.Tests.UnitTests.Services;

public sealed class UploadedFileServiceTests
{
    private static readonly byte[] _bytes = [4, 5, 6];
    private static readonly Guid _entityId = Guid.NewGuid();
    private readonly Mock<IFilesUnitOfWork> _unitOfWork = new();
    private readonly Mock<IUploadedFileRepository> _repository = new();
    private readonly Mock<IMapper> _mapper = new();
    private readonly UploadedFileService _service;

    private static UploadedFile CreateFile(bool isPublic) => new()
    {
        Id = _entityId,
        OriginalFileName = isPublic ? "photo.jpg" : "private.pdf",
        SystemFileName = "stored-file",
        Extension = isPublic ? ".jpg" : ".pdf",
        FileType = isPublic ? "image/jpeg" : "application/pdf",
        Content = _bytes,
        IsPublic = isPublic,
        IsSavedInDatabase = true
    };

    private static UploadFileRequest CreateUploadRequest(byte[] bytes)
    {
        var stream = new MemoryStream(bytes);
        var formFile = new FormFile(stream, 0, bytes.Length, "File", "photo.jpg")
        {
            Headers = new HeaderDictionary(),
            ContentType = "image/jpeg"
        };

        return new UploadFileRequest { File = formFile, IsPublic = true };
    }

    public UploadedFileServiceTests()
    {
        _unitOfWork.SetupGet(unitOfWork => unitOfWork.UploadedFile).Returns(_repository.Object);
        _service = new UploadedFileService(_unitOfWork.Object, _mapper.Object);
    }

    // Contract check: copies upload bytes and saves the new file;
    // A pass confirms the repository receives the content and the service saves the changes;
    // Failure means the content was not copied or the save was skipped.
    [Fact]
    public async Task UploadAsync_CopiesFileContentAndSavesChanges()
    {
        var request = CreateUploadRequest(_bytes);
        var entity = new UploadedFile();
        var response = new UploadFileResponse { OriginalFileName = "photo.jpg" };

        _mapper.Setup(mapper => mapper.Map<UploadedFile>(request)).Returns(entity);
        _repository.Setup(repository => repository.AddAsync(entity, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);
        _mapper.Setup(mapper => mapper.Map<UploadFileResponse>(entity)).Returns(response);

        var result = await _service.UploadAsync(request, TestContext.Current.CancellationToken);

        Assert.Same(response, result);
        Assert.Equal(_bytes, entity.Content);
        _repository.Verify(repository => repository.AddAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Contract check: downloads a public file;
    // A pass confirms the service returns the expected stream and file metadata;
    // Failure means the returned content or metadata differs.
    [Fact]
    public async Task DownloadAsync_ReturnsPublicFileStream()
    {
        var entity = CreateFile(isPublic: true);
        _repository.Setup(repository => repository.GetPublicForDownloadAsync(_entityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var result = await _service.DownloadAsync(_entityId, TestContext.Current.CancellationToken);

        Assert.Equal("image/jpeg", result.ContentType);
        Assert.Equal("photo.jpg", result.FileName);
        using var copy = new MemoryStream();
        await result.Content.CopyToAsync(copy, TestContext.Current.CancellationToken);
        Assert.Equal(_bytes, copy.ToArray());
        _repository.Verify(repository => repository.GetPublicForDownloadAsync(_entityId, It.IsAny<CancellationToken>()), Times.Once);
    }

    // Contract check: handles a missing public download result;
    // A pass confirms the service throws the expected not-found exception;
    // Failure means the unavailable file was handled incorrectly.
    [Fact]
    public async Task DownloadAsync_ThrowsNotFoundWhenFileIsNotPublicOrMissing()
    {
        _repository.Setup(repository => repository.GetPublicForDownloadAsync(_entityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UploadedFile?)null);

        await Assert.ThrowsAsync<CxException>(() => _service.DownloadAsync(_entityId, TestContext.Current.CancellationToken));
    }

    // Contract check: downloads a private file;
    // A pass confirms the private lookup returns the expected file content;
    // Failure means the private download result differs.
    [Fact]
    public async Task DownloadPrivateAsync_ReturnsPrivateFileStream()
    {
        var entity = CreateFile(isPublic: false);
        _repository.Setup(repository => repository.GetPrivateForDownloadAsync(_entityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(entity);

        var result = await _service.DownloadPrivateAsync(_entityId, TestContext.Current.CancellationToken);

        Assert.Equal("application/pdf", result.ContentType);
        Assert.Equal("private.pdf", result.FileName);
        _repository.Verify(repository => repository.GetPrivateForDownloadAsync(_entityId, It.IsAny<CancellationToken>()), Times.Once);
        result.Content.Dispose();
    }

    // Contract check: handles a missing private download result;
    // A pass confirms the service throws the expected not-found exception;
    // Failure means the unavailable private file was handled incorrectly.
    [Fact]
    public async Task DownloadPrivateAsync_ThrowsNotFoundWhenFileIsPublicOrMissing()
    {
        _repository.Setup(repository => repository.GetPrivateForDownloadAsync(_entityId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((UploadedFile?)null);

        await Assert.ThrowsAsync<CxException>(() => _service.DownloadPrivateAsync(_entityId, TestContext.Current.CancellationToken));
    }

    // Contract check: maps and saves file metadata changes;
    // A pass confirms the updated file is persisted and the response is returned;
    // Failure means mapping, persistence, or response handling changed.
    [Fact]
    public async Task UpdateAsync_MapsUpdatesAndPersists()
    {
        var existing = CreateFile(isPublic: false);
        var request = new UpdateFileRequest { Description = "Updated description", IsPublic = true };
        var response = new UploadFileResponse { Id = _entityId, Description = request.Description, IsPublic = true };

        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_entityId))
            .ReturnsAsync(existing);
        _repository.Setup(repository => repository.UpdateAsync(existing, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existing);
        _mapper.Setup(mapper => mapper.Map<UploadedFile>(request)).Returns(existing);
        _mapper.Setup(mapper => mapper.Map<UploadFileResponse>(existing)).Returns(response);

        var result = await _service.UpdateAsync(_entityId, request, TestContext.Current.CancellationToken);

        Assert.Same(response, result);
        _repository.Verify(repository => repository.UpdateAsync(existing, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Contract check: handles an update for a missing file;
    // A pass confirms the service throws the expected not-found exception;
    // Failure means the missing file was handled incorrectly.
    [Fact]
    public async Task UpdateAsync_ThrowsNotFoundWhenFileDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_entityId))
            .ReturnsAsync((UploadedFile?)null);

        await Assert.ThrowsAsync<CxException>(() => _service.UpdateAsync(_entityId, new UpdateFileRequest(), TestContext.Current.CancellationToken));
        _repository.Verify(repository => repository.UpdateAsync(It.IsAny<UploadedFile>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    // Contract check: removes an existing file and saves changes;
    // A pass confirms the service calls the repository removal and saves the result;
    // Failure means the removal or save was skipped.
    [Fact]
    public async Task RemoveAsync_RemovesAndSavesChanges()
    {
        var entity = CreateFile(isPublic: false);
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_entityId)).ReturnsAsync(entity);
        _repository.Setup(repository => repository.RemoveAsync(entity, It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        await _service.RemoveAsync(_entityId, TestContext.Current.CancellationToken);

        _repository.Verify(repository => repository.RemoveAsync(entity, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(unitOfWork => unitOfWork.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    // Contract check: handles removal of a missing file;
    // A pass confirms the service throws the expected not-found exception;
    // Failure means the missing file was handled incorrectly.
    [Fact]
    public async Task RemoveAsync_ThrowsNotFoundWhenFileDoesNotExist()
    {
        _repository.Setup(repository => repository.GetByIdOrDefaultAsync(_entityId)).ReturnsAsync((UploadedFile?)null);

        await Assert.ThrowsAsync<CxException>(() => _service.RemoveAsync(_entityId, TestContext.Current.CancellationToken));
        _repository.Verify(repository => repository.RemoveAsync(It.IsAny<UploadedFile>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
