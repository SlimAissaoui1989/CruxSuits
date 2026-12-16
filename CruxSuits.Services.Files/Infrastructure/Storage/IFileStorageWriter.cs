namespace CruxSuits.Services.Files.Infrastructure.Storage;

public interface IFileStorageWriter
{
    Task WriteAndVerifyAsync(string destinationPath, byte[] content, CancellationToken cancellationToken);

    void DeleteIfExists(string path);
}
