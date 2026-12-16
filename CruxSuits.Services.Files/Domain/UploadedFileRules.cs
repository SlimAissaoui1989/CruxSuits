namespace CruxSuits.Services.Files.Domain;

// Rules shared by the upload and metadata workflows. HTTP authorization and storage I/O stay outside this type.
public static class UploadedFileRules
{
    public static void RequireContent(byte[] content)
    {
        ArgumentNullException.ThrowIfNull(content);
        if (content.Length == 0)
            throw new ArgumentException("Uploaded content must not be empty.", nameof(content));
    }

    public static bool CanDownload(bool isPublic, bool privateRoute) => isPublic != privateRoute;

}
