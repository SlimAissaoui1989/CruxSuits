using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Tests.Files.BddTests;

internal sealed class FilesBddFixture : TestApiFixture<FilesContext>
{
    private static readonly string StorageParent = Path.GetFullPath(
        Path.Combine(Path.GetTempPath(), "CruxSuitsFilesBddTests"));
    private readonly string _storageRoot = Path.Combine(StorageParent, Guid.NewGuid().ToString("N"));

    public FilesBddFixture()
        : base("files", "bdd", databaseProvider: null, localConnectionString: null, factory: new FilesBddApiFactory())
    {
    }

    protected override Task BeforeInitializeAsync(CancellationToken cancellationToken)
    {
        Directory.CreateDirectory(_storageRoot);
        EnvironmentVariables["FileStorage__RootPath"] = _storageRoot;
        return Task.CompletedTask;
    }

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
