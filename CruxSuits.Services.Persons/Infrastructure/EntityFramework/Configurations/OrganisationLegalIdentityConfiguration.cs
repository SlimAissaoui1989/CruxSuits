using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.EFConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationLegalIdentityConfiguration : IEntityTypeConfiguration<OrganisationLegalIdentity>
    {
        public void Configure(EntityTypeBuilder<OrganisationLegalIdentity> builder)
        {
            builder.HasIndex(x => new { x.CountryId, x.OrganisationLegalIdentityTypeId, x.IdentificationNumber })
                .IsUnique();
            builder.Property(x => x.OrganisationId).HasColumnName("CompanyId");
            builder.Property(x => x.OrganisationLegalIdentityTypeId).HasColumnName("CompanyLegalIdentityTypeId");
            builder.Property(x => x.Files)
                .HasJsonGuidCollectionConversion();
        }
    }
}
