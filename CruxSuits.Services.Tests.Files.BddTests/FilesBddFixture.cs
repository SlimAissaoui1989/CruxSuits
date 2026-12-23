using System.Net.Http.Headers;
using CruxSuits.Services.Files.Infrastructure.EntityFramework;
using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using CruxSuits.Tests.Shared;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CruxSuits.Services.Tests.Files.BddTests;

internal sealed class FilesBddFixture : TestApiFixture<FilesContext>
{
    internal static readonly byte[] TestImageBytes = [0xFF, 0xD8, 0xFF, 0xE0, 0x00, 0x10, 0x4A, 0x46, 0x49, 0x46, 0x00, 0x01, 0x01, 0x00, 0x00, 0x01];
    internal static readonly byte[] TestArchiveBytes = [0x01, 0x02, 0x03];
    private readonly Dictionary<(string FileName, bool IsPublic), Guid> _sharedFileIds = new();
    private readonly bool _seedSharedFiles;
    private static readonly string StorageParent = Path.GetFullPath(
        Path.Combine(Path.GetTempPath(), "CruxSuitsFilesBddTests"));
    private readonly string _storageRoot = Path.Combine(StorageParent, Guid.NewGuid().ToString("N"));

    public FilesBddFixture(bool seedSharedFiles = false)
        : base("files", "bdd", databaseProvider: null, localConnectionString: null, factory: new FilesBddApiFactory())
    {
        _seedSharedFiles = seedSharedFiles;
    }

    protected override async Task AfterInitializeAsync(CancellationToken cancellationToken)
    {
        await base.AfterInitializeAsync(cancellationToken);
        if (!_seedSharedFiles) return;
        await using var scope = Factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<FilesContext>();
        foreach (var file in new[]
        {
            ("bdd-file.jpg", false, TestImageBytes), ("bdd-file.jpg", true, TestImageBytes),
            ("bdd-image.jpg", false, TestImageBytes), ("bdd-image.jpg", true, TestImageBytes),
            ("bdd-archive.zip", false, TestArchiveBytes), ("bdd-archive.zip", true, TestArchiveBytes)
        })
        {
            var extension = Path.GetExtension(file.Item1);
            var id = Guid.NewGuid();
            var entity = new UploadedFile
            {
                Id = id,
                OriginalFileName = file.Item1,
                SystemFileName = $"{Path.GetFileNameWithoutExtension(file.Item1)}-{Guid.NewGuid():N}{extension}",
                Extension = extension,
                FileType = extension == ".zip" ? "application/zip" : "image/jpeg",
                SizeInBytes = file.Item3.LongLength,
                Content = file.Item3,
                IsPublic = file.Item2,
                IsSavedInDatabase = true,
                CreatedDate = DateTime.UtcNow
            };
            context.UploadedFiles.Add(entity);
            _sharedFileIds[(file.Item1, file.Item2)] = id;
        }
        await context.SaveChangesAsync(cancellationToken);
    }

    internal Guid GetSharedFileId(string fileName, bool isPublic) => _sharedFileIds[(fileName, isPublic)];

    internal static MultipartFormDataContent CreateUploadContent(string fileName, byte[] bytes, bool isSavedInDatabase, bool isPublic, string? description = null)
    {
        var multipart = new MultipartFormDataContent();
        var file = new ByteArrayContent(bytes);
        file.Headers.ContentType = new MediaTypeHeaderValue(GetContentType(fileName));
        multipart.Add(file, "File", fileName);
        multipart.Add(new StringContent(isSavedInDatabase.ToString()), "IsSavedInDatabase");
        multipart.Add(new StringContent(isPublic.ToString()), "IsPublic");
        if (description is not null) multipart.Add(new StringContent(description), "Description");
        return multipart;
    }

    private static string GetContentType(string fileName) => Path.GetExtension(fileName).ToLowerInvariant() switch
    {
        ".jpg" or ".jpeg" => "image/jpeg", ".png" => "image/png", ".pdf" => "application/pdf",
        ".zip" => "application/zip", _ => "application/octet-stream"
    };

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
