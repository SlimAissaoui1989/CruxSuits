using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class EMailTypeNameConfiguration : IEntityTypeConfiguration<EMailTypeName>
    {
        public void Configure(EntityTypeBuilder<EMailTypeName> builder)
        {
            builder.ToTable("EMailTypeNames");

            builder.HasIndex(name => new { name.EMailTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.EMailType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.EMailTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new EMailTypeName { Id = 1, EMailTypeId = 1, LanguageId = "en", Name = "Personal" },
                new EMailTypeName { Id = 2, EMailTypeId = 1, LanguageId = "fr", Name = "Personnel" },
                new EMailTypeName { Id = 3, EMailTypeId = 1, LanguageId = "ar", Name = "شخصي" },
                new EMailTypeName { Id = 4, EMailTypeId = 2, LanguageId = "en", Name = "Work" },
                new EMailTypeName { Id = 5, EMailTypeId = 2, LanguageId = "fr", Name = "Professionnel" },
                new EMailTypeName { Id = 6, EMailTypeId = 2, LanguageId = "ar", Name = "العمل" },
                new EMailTypeName { Id = 7, EMailTypeId = 3, LanguageId = "en", Name = "General contact" },
                new EMailTypeName { Id = 8, EMailTypeId = 3, LanguageId = "fr", Name = "Contact général" },
                new EMailTypeName { Id = 9, EMailTypeId = 3, LanguageId = "ar", Name = "الاتصال العام" },
                new EMailTypeName { Id = 10, EMailTypeId = 4, LanguageId = "en", Name = "Billing" },
                new EMailTypeName { Id = 11, EMailTypeId = 4, LanguageId = "fr", Name = "Facturation" },
                new EMailTypeName { Id = 12, EMailTypeId = 4, LanguageId = "ar", Name = "الفوترة" }
            );
        }
    }
}
