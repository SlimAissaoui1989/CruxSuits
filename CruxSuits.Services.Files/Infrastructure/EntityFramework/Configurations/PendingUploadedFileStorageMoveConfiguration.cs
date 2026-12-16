using CruxSuits.Services.Files.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Files.Infrastructure.EntityFramework.Configurations;

internal sealed class PendingUploadedFileStorageMoveConfiguration
    : IEntityTypeConfiguration<PendingUploadedFileStorageMove>
{
    public void Configure(EntityTypeBuilder<PendingUploadedFileStorageMove> builder)
    {
        builder.HasKey(move => move.UploadedFileId);
        builder.Property(move => move.Content).IsRequired();
        builder.Property(move => move.DestinationPath).HasMaxLength(2048).IsRequired();
        builder.Property(move => move.CreatedAtUtc).IsRequired();
        builder.HasOne<UploadedFile>()
            .WithMany()
            .HasForeignKey(move => move.UploadedFileId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
