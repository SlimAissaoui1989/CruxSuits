using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationLegalIdentityTypeConfiguration : IEntityTypeConfiguration<OrganisationLegalIdentityType>
    {
        public void Configure(EntityTypeBuilder<OrganisationLegalIdentityType> builder)
        {
            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new OrganisationLegalIdentityType { Id = "REG", CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "TAX", CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "VAT", CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "LEI", CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationLegalIdentityType { Id = "LIC", CreatedDate = defaultDate, IsDeleted = false }
            );
        }
    }
}
