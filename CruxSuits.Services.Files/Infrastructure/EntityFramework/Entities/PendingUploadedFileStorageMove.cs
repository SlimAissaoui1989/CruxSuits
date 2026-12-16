using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;

public sealed class PendingUploadedFileStorageMove
{
    [Key]
    public Guid UploadedFileId { get; set; }

    [Column(TypeName = "varbinary(max)")]
    public byte[] Content { get; set; } = null!;

    [MaxLength(2048)]
    public string DestinationPath { get; set; } = null!;

    public DateTime CreatedAtUtc { get; set; }
}
