using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class NaturalPersonIdentityTypeNameConfiguration : IEntityTypeConfiguration<NaturalPersonIdentityTypeName>
    {
        public void Configure(EntityTypeBuilder<NaturalPersonIdentityTypeName> builder)
        {
            builder.ToTable("NaturalPersonIdentityTypeNames");

            builder.HasIndex(name => new { name.NaturalPersonIdentityTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.NaturalPersonIdentityType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.NaturalPersonIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new NaturalPersonIdentityTypeName { Id = 1, NaturalPersonIdentityTypeId = "PASS", LanguageId = "en", Name = "Passport" },
                new NaturalPersonIdentityTypeName { Id = 2, NaturalPersonIdentityTypeId = "PASS", LanguageId = "fr", Name = "Passeport" },
                new NaturalPersonIdentityTypeName { Id = 3, NaturalPersonIdentityTypeId = "PASS", LanguageId = "ar", Name = "جواز سفر" },
                new NaturalPersonIdentityTypeName { Id = 4, NaturalPersonIdentityTypeId = "ID", LanguageId = "en", Name = "Identity card" },
                new NaturalPersonIdentityTypeName { Id = 5, NaturalPersonIdentityTypeId = "ID", LanguageId = "fr", Name = "Carte d'identité" },
                new NaturalPersonIdentityTypeName { Id = 6, NaturalPersonIdentityTypeId = "ID", LanguageId = "ar", Name = "بطاقة الهوية" },
                new NaturalPersonIdentityTypeName { Id = 7, NaturalPersonIdentityTypeId = "DL", LanguageId = "en", Name = "Driving licence" },
                new NaturalPersonIdentityTypeName { Id = 8, NaturalPersonIdentityTypeId = "DL", LanguageId = "fr", Name = "Permis de conduire" },
                new NaturalPersonIdentityTypeName { Id = 9, NaturalPersonIdentityTypeId = "DL", LanguageId = "ar", Name = "رخصة القيادة" },
                new NaturalPersonIdentityTypeName { Id = 10, NaturalPersonIdentityTypeId = "RC", LanguageId = "en", Name = "Residence card" },
                new NaturalPersonIdentityTypeName { Id = 11, NaturalPersonIdentityTypeId = "RC", LanguageId = "fr", Name = "Carte de séjour" },
                new NaturalPersonIdentityTypeName { Id = 12, NaturalPersonIdentityTypeId = "RC", LanguageId = "ar", Name = "بطاقة الإقامة" }
            );
        }
    }
}
