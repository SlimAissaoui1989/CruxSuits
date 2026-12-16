using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using CruxSuits.Services.Files.Infrastructure.Storage;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Xunit;

[assembly: AssemblyFixture(typeof(CruxSuits.Services.Files.Tests.IntegrationTests.FilesServiceIntegrationFixture))]

namespace CruxSuits.Services.Files.Tests.IntegrationTests;

public sealed class FilesServiceIntegrationFixture : TestApiFixture<FilesContext>, IAsyncLifetime
{
    private static readonly string StorageParent = Path.GetFullPath(
        Path.Combine(Path.GetTempPath(), "CruxSuitsFilesIntegrationTests"));
    private readonly string _storageRoot = Path.Combine(StorageParent, Guid.NewGuid().ToString("N"));

    public FilesServiceIntegrationFixture()
        : this(null, null)
    {
    }

    internal FilesServiceIntegrationFixture(
        IFileStorageWriter? fileStorageWriter,
        ISaveChangesInterceptor? saveChangesInterceptor)
        : base(
            "files",
            "integration",
            databaseProvider: null,
            localConnectionString: null,
            factory: new FilesApiFactory(fileStorageWriter, saveChangesInterceptor))
    {
    }

    protected override Task BeforeInitializeAsync(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_storageRoot);
        EnvironmentVariables["FileStorage__RootPath"] = _storageRoot;
        return Task.CompletedTask;
    }

    ValueTask IAsyncLifetime.InitializeAsync() => new(InitializeAsync());

    ValueTask IAsyncDisposable.DisposeAsync() => new(DisposeAsync());

    public override async Task DisposeAsync()
    {
        try
        {
            await base.DisposeAsync();
        }
        finally
        {
            var path = Path.GetFullPath(_storageRoot);
            if (string.Equals(Path.GetDirectoryName(path), StorageParent, StringComparison.OrdinalIgnoreCase)
                && Directory.Exists(path))
                Directory.Delete(path, recursive: true);
        }
    }
}
