namespace CruxSuits.Services.Files.Infrastructure.Storage;

public sealed class LocalFileStorageWriter : IFileStorageWriter
{
    public async Task WriteAndVerifyAsync(
        string destinationPath,
        byte[] content,
        CancellationToken cancellationToken)
    {
        var existingContent = await TryReadAsync(destinationPath, cancellationToken);
        if (existingContent is not null && existingContent.AsSpan().SequenceEqual(content))
            return;

        var directory = Path.GetDirectoryName(destinationPath)
            ?? throw new InvalidOperationException("The destination path must include a directory.");
        var temporaryPath = $"{destinationPath}.pending";

        try
        {
            Directory.CreateDirectory(directory);
            await using (var stream = new FileStream(
                temporaryPath,
                FileMode.Create,
                FileAccess.Write,
                FileShare.None,
                81920,
                FileOptions.Asynchronous | FileOptions.WriteThrough))
            {
                await stream.WriteAsync(content, cancellationToken);
                await stream.FlushAsync(cancellationToken);
                stream.Flush(flushToDisk: true);
            }

            var stagedContent = await File.ReadAllBytesAsync(temporaryPath, cancellationToken);
            if (!stagedContent.AsSpan().SequenceEqual(content))
                throw new IOException("The staged file content did not match the database copy.");

            File.Move(temporaryPath, destinationPath, overwrite: true);
            var writtenContent = await File.ReadAllBytesAsync(destinationPath, cancellationToken);
            if (!writtenContent.AsSpan().SequenceEqual(content))
                throw new IOException("The written file content did not match the database copy.");
        }
        finally
        {
            DeleteIfExists(temporaryPath);
        }
    }

    public void DeleteIfExists(string path)
    {
        if (File.Exists(path))
            File.Delete(path);
    }

    private static async Task<byte[]?> TryReadAsync(string path, CancellationToken cancellationToken)
    {
        if (!File.Exists(path))
            return null;

        return await File.ReadAllBytesAsync(path, cancellationToken);
    }
}
