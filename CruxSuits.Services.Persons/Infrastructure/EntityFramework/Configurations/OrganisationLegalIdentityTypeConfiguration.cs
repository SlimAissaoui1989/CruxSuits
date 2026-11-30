using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CruxSuits.Services.Shared.EFConversion;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationLegalIdentityTypeConfiguration : IEntityTypeConfiguration<OrganisationLegalIdentityType>
    {
        public void Configure(EntityTypeBuilder<OrganisationLegalIdentityType> builder)
        {
            builder.Property(x => x.Names)
                .HasJsonLongCollectionConversion();

            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new OrganisationLegalIdentityType { Id = "REG", Names = new long[] { 1276, 1277, 1278 }, CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "TAX", Names = new long[] { 1279, 1280, 1281 }, CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "VAT", Names = new long[] { 1282, 1283, 1284 }, CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "LEI", Names = new long[] { 1285, 1286, 1287 }, CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "LIC", Names = new long[] { 1288, 1289, 1290 }, CreatedDate = defaultDate, IsDeleted = false }
            );
        }
    }
}
