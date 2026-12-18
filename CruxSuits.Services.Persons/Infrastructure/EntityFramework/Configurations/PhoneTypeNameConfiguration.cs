using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class PhoneTypeNameConfiguration : IEntityTypeConfiguration<PhoneTypeName>
    {
        public void Configure(EntityTypeBuilder<PhoneTypeName> builder)
        {
            builder.ToTable("PhoneTypeNames");

            builder.HasIndex(name => new { name.PhoneTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.PhoneType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.PhoneTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new PhoneTypeName { Id = 1, PhoneTypeId = "Mob", LanguageId = "en", Name = "Mobile" },
                new PhoneTypeName { Id = 2, PhoneTypeId = "Mob", LanguageId = "fr", Name = "Mobile" },
                new PhoneTypeName { Id = 3, PhoneTypeId = "Mob", LanguageId = "ar", Name = "هاتف محمول" },
                new PhoneTypeName { Id = 4, PhoneTypeId = "Hom", LanguageId = "en", Name = "Home" },
                new PhoneTypeName { Id = 5, PhoneTypeId = "Hom", LanguageId = "fr", Name = "Domicile" },
                new PhoneTypeName { Id = 6, PhoneTypeId = "Hom", LanguageId = "ar", Name = "هاتف المنزل" },
                new PhoneTypeName { Id = 7, PhoneTypeId = "Wrk", LanguageId = "en", Name = "Work" },
                new PhoneTypeName { Id = 8, PhoneTypeId = "Wrk", LanguageId = "fr", Name = "Travail" },
                new PhoneTypeName { Id = 9, PhoneTypeId = "Wrk", LanguageId = "ar", Name = "هاتف العمل" },
                new PhoneTypeName { Id = 10, PhoneTypeId = "Fax", LanguageId = "en", Name = "Fax" },
                new PhoneTypeName { Id = 11, PhoneTypeId = "Fax", LanguageId = "fr", Name = "Fax" },
                new PhoneTypeName { Id = 12, PhoneTypeId = "Fax", LanguageId = "ar", Name = "فاكس" }
            );
        }
    }
}
