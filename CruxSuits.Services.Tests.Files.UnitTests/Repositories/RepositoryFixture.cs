using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Interceptors;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern;
using CruxSuits.Services.Files.Infrastructure.RepositoryPattern.Repositories;
using CruxSuits.Services.Files.Infrastructure.Storage;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using CruxIT.Library.DataToolkit.RepositoryPattern.Repositories;
using System.Diagnostics;
using CruxIT.Library.DataToolkit.EntityFramework.Enums;

namespace CruxSuits.Services.Files.Tests.UnitTests.Repositories;

internal sealed class RepositoryFixture : IDisposable
{
    private readonly Mock<IFilesUnitOfWork> _unitOfWork = new();
    private readonly Mock<ITraceRepository> _traceRepository = new();

    public RepositoryFixture(
        string? databaseName = null,
        string? rootPath = null,
        IFileStorageWriter? fileStorageWriter = null,
        ISaveChangesInterceptor? saveChangesInterceptor = null)
    {
        DatabaseName = databaseName ?? Guid.NewGuid().ToString("N");
        RootPath = rootPath ?? Path.Combine(Path.GetTempPath(), "CruxSuitsRepositoryTests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(RootPath);

        var optionsBuilder = new DbContextOptionsBuilder<FilesContext>()
            .UseInMemoryDatabase(DatabaseName);
        if (saveChangesInterceptor is not null)
            optionsBuilder.AddInterceptors(saveChangesInterceptor);
        var options = optionsBuilder.Options;
        Context = new FilesContext(options);
        DbSet<UploadedFile> uploadedFilesDbSet = Context.UploadedFiles;

        PendingOperations = new PendingFileStorageOperations(NullLogger<PendingFileStorageOperations>.Instance);

        _unitOfWork
            .As<CruxIT.Library.DataToolkit.RepositoryPattern.IUnitOfWork>()
            .SetupGet(unitOfWork => unitOfWork.DbContext)
            .Returns(Context);
        _unitOfWork.SetupGet(unitOfWork => unitOfWork.DbContext).Returns(Context);
        _unitOfWork.SetupGet(unitOfWork => unitOfWork.CurrentUserName).Returns("test-user");
        _unitOfWork.SetupGet(unitOfWork => unitOfWork.CurrentUserId).Returns(Guid.NewGuid());
        _unitOfWork.SetupGet(unitOfWork => unitOfWork.Trace).Returns(_traceRepository.Object);
        _unitOfWork.Setup(unitOfWork => unitOfWork.Set<UploadedFile>()).Returns(uploadedFilesDbSet);

        _traceRepository
            .Setup(repository => repository.Add<UploadedFile,Guid>(It.IsAny<UploadedFile>(), It.IsAny<ActionTypes>(), It.IsAny<CancellationToken>()));

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["FileStorage:RootPath"] = RootPath
            })
            .Build();
        var environment = new Mock<IWebHostEnvironment>();
        environment.SetupGet(value => value.ContentRootPath).Returns(RootPath);

        Repository = new UploadedFileRepository(
            _unitOfWork.Object,
            configuration,
            environment.Object,
            PendingOperations,
            fileStorageWriter ?? new LocalFileStorageWriter(),
            NullLogger<UploadedFileRepository>.Instance,
            Mock.Of<IMapper>());
    }

    public FilesContext Context { get; }
    public UploadedFileRepository Repository { get; }
    public PendingFileStorageOperations PendingOperations { get; }
    public string RootPath { get; }
    public string DatabaseName { get; }

    public UploadedFile CreateStoredDiskFile(byte[] content, bool isPublic)
    {
        var userDirectory = Path.Combine(RootPath, "test-user_test");
        Directory.CreateDirectory(userDirectory);
        var path = Path.Combine(userDirectory, $"{Guid.NewGuid():N}.jpg");
        File.WriteAllBytes(path, content);
        var entity = CreateEntity(null, isPublic, isSavedInDatabase: false);
        entity.AbsolutePath = path;
        return entity;
    }

    public static UploadedFile CreateEntity(byte[]? content, bool isPublic, bool isSavedInDatabase) => new()
    {
        Id = Guid.NewGuid(),
        OriginalFileName = "photo.jpg",
        SystemFileName = "photo.jpg",
        Extension = ".jpg",
        FileType = "image/jpeg",
        Description = "File description",
        SizeInBytes = content?.LongLength ?? 0,
        Content = content,
        IsPublic = isPublic,
        IsSavedInDatabase = isSavedInDatabase
    };

    public void Dispose()
    {
        Context.Dispose();
        if (Directory.Exists(RootPath))
            Directory.Delete(RootPath, recursive: true);
    }
}
