using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationLegalIdentityTypeNameConfiguration : IEntityTypeConfiguration<OrganisationLegalIdentityTypeName>
    {
        public void Configure(EntityTypeBuilder<OrganisationLegalIdentityTypeName> builder)
        {
            builder.ToTable("OrganisationLegalIdentityTypeNames");

            builder.HasIndex(name => new { name.OrganisationLegalIdentityTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.OrganisationLegalIdentityType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.OrganisationLegalIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new OrganisationLegalIdentityTypeName { Id = 1, OrganisationLegalIdentityTypeId = "REG", LanguageId = "en", Name = "Registration number" },
                new OrganisationLegalIdentityTypeName { Id = 2, OrganisationLegalIdentityTypeId = "REG", LanguageId = "fr", Name = "Numéro d'immatriculation" },
                new OrganisationLegalIdentityTypeName { Id = 3, OrganisationLegalIdentityTypeId = "REG", LanguageId = "ar", Name = "رقم التسجيل" },
                new OrganisationLegalIdentityTypeName { Id = 4, OrganisationLegalIdentityTypeId = "TAX", LanguageId = "en", Name = "Tax identification number" },
                new OrganisationLegalIdentityTypeName { Id = 5, OrganisationLegalIdentityTypeId = "TAX", LanguageId = "fr", Name = "Matricule fiscal" },
                new OrganisationLegalIdentityTypeName { Id = 6, OrganisationLegalIdentityTypeId = "TAX", LanguageId = "ar", Name = "المعرف الجبائي" },
                new OrganisationLegalIdentityTypeName { Id = 7, OrganisationLegalIdentityTypeId = "VAT", LanguageId = "en", Name = "VAT number" },
                new OrganisationLegalIdentityTypeName { Id = 8, OrganisationLegalIdentityTypeId = "VAT", LanguageId = "fr", Name = "Numéro de TVA" },
                new OrganisationLegalIdentityTypeName { Id = 9, OrganisationLegalIdentityTypeId = "VAT", LanguageId = "ar", Name = "رقم التسجيل في الأداء على القيمة المضافة" },
                new OrganisationLegalIdentityTypeName { Id = 10, OrganisationLegalIdentityTypeId = "LEI", LanguageId = "en", Name = "Legal entity identifier" },
                new OrganisationLegalIdentityTypeName { Id = 11, OrganisationLegalIdentityTypeId = "LEI", LanguageId = "fr", Name = "Identifiant d'entité juridique" },
                new OrganisationLegalIdentityTypeName { Id = 12, OrganisationLegalIdentityTypeId = "LEI", LanguageId = "ar", Name = "معرف الكيان القانوني" },
                new OrganisationLegalIdentityTypeName { Id = 13, OrganisationLegalIdentityTypeId = "LIC", LanguageId = "en", Name = "Licence number" },
                new OrganisationLegalIdentityTypeName { Id = 14, OrganisationLegalIdentityTypeId = "LIC", LanguageId = "fr", Name = "Numéro de licence" },
                new OrganisationLegalIdentityTypeName { Id = 15, OrganisationLegalIdentityTypeId = "LIC", LanguageId = "ar", Name = "رقم الترخيص" }
            );
        }
    }
}
