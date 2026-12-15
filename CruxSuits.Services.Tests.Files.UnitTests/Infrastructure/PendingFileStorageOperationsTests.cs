using CruxSuits.Services.Files.Infrastructure.EntityFramework.Interceptors;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace CruxSuits.Services.Files.Tests.UnitTests.Infrastructure;

public sealed class PendingFileStorageOperationsTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "CruxSuitsFilesTests", Guid.NewGuid().ToString("N"));
    private readonly PendingFileStorageOperations _operations = new(NullLogger<PendingFileStorageOperations>.Instance);
    private readonly string _temporaryPath;
    private readonly byte[] _bytes = [1, 2, 3];
    private readonly Guid _contextId = Guid.NewGuid();

    public PendingFileStorageOperationsTests()
    {
        Directory.CreateDirectory(_directory);
        _temporaryPath = Path.Combine(_directory, "file.pending");
        File.WriteAllBytes(_temporaryPath, _bytes);
    }

    private string CreateFile(string name, ReadOnlySpan<byte> bytes)
    {
        var path = Path.Combine(_directory, name);
        if (bytes.Length > 0)
            File.WriteAllBytes(path, bytes);
        return path;
    }

    // Contract check: publishes a staged upload to its destination;
    // A pass confirms the destination contains the staged bytes;
    // Failure means the upload was not published correctly.
    [Fact]
    public void Publish_MovesStagedUploadToDestination()
    {
        string destinationPath = CreateFile("file.jpg", []);
        _operations.Register(_contextId, _temporaryPath, destinationPath);

        _operations.Publish(_contextId);

        Assert.False(File.Exists(_temporaryPath));
        Assert.Equal(_bytes, File.ReadAllBytes(destinationPath));
    }

    // Contract check: rolls back staged writes and queued deletions;
    // A pass confirms the temporary upload is removed and the existing file remains;
    // Failure means rollback left a temporary file or deleted an existing file.
    [Fact]
    public void Rollback_DeletesStagedUploadAndCancelsPendingDelete()
    {
        var existingPath = CreateFile("existing.jpg", _bytes);

        _operations.Register(_contextId, _temporaryPath, Path.Combine(_directory, "final.jpg"));
        _operations.RegisterDeleteOnCommit(_contextId, existingPath);

        _operations.Rollback(_contextId);

        Assert.False(File.Exists(_temporaryPath));
        Assert.True(File.Exists(existingPath));
    }

    // Contract check: publishes a queued deletion;
    // A pass confirms the scheduled file is removed when the operations are published;
    // Failure means the file remains after publication.
    [Fact]
    public void Publish_DeletesFileScheduledForDeletionAfterCommit()
    {
        var existingPath = CreateFile("existing.jpg", _bytes);

        _operations.RegisterDeleteOnCommit(_contextId, existingPath);

        _operations.Publish(_contextId);

        Assert.False(File.Exists(existingPath));
    }

    public void Dispose()
    {
        if (Directory.Exists(_directory))
            Directory.Delete(_directory, recursive: true);
    }
}
