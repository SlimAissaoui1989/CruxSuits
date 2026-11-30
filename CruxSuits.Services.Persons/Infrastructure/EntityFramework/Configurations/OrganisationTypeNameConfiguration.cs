using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationTypeNameConfiguration : IEntityTypeConfiguration<OrganisationTypeName>
    {
        public void Configure(EntityTypeBuilder<OrganisationTypeName> builder)
        {
            builder.ToTable("OrganisationTypeNames");

            builder.HasIndex(name => new { name.OrganisationTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.OrganisationType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.OrganisationTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new OrganisationTypeName { Id = 1, OrganisationTypeId = 1, LanguageId = "en", Name = "Commercial company" },
                new OrganisationTypeName { Id = 2, OrganisationTypeId = 1, LanguageId = "fr", Name = "Société commerciale" },
                new OrganisationTypeName { Id = 3, OrganisationTypeId = 1, LanguageId = "ar", Name = "شركة تجارية" },
                new OrganisationTypeName { Id = 4, OrganisationTypeId = 2, LanguageId = "en", Name = "Non-profit organisation" },
                new OrganisationTypeName { Id = 5, OrganisationTypeId = 2, LanguageId = "fr", Name = "Organisation à but non lucratif" },
                new OrganisationTypeName { Id = 6, OrganisationTypeId = 2, LanguageId = "ar", Name = "منظمة غير ربحية" },
                new OrganisationTypeName { Id = 7, OrganisationTypeId = 3, LanguageId = "en", Name = "Government agency" },
                new OrganisationTypeName { Id = 8, OrganisationTypeId = 3, LanguageId = "fr", Name = "Organisme gouvernemental" },
                new OrganisationTypeName { Id = 9, OrganisationTypeId = 3, LanguageId = "ar", Name = "جهة حكومية" }
            );
        }
    }
}
