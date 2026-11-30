using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class AddressTypeConfiguration : IEntityTypeConfiguration<AddressType>
    {
        public void Configure(EntityTypeBuilder<AddressType> builder)
        {
            builder.ToTable("AddressTypes");

            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new AddressType { Id = 1, IsNaturalPersonAddressType = false, IsOrganisationAddressType = true, CreatedDate = defaultDate, IsDeleted = false },
                new AddressType { Id = 2, IsNaturalPersonAddressType = false, IsOrganisationAddressType = true, CreatedDate = defaultDate, IsDeleted = false },
                new AddressType { Id = 3, IsNaturalPersonAddressType = false, IsOrganisationAddressType = true, CreatedDate = defaultDate, IsDeleted = false },
                new AddressType { Id = 4, IsNaturalPersonAddressType = true, IsOrganisationAddressType = false, CreatedDate = defaultDate, IsDeleted = false },
                new AddressType { Id = 5, IsNaturalPersonAddressType = true, IsOrganisationAddressType = false, CreatedDate = defaultDate, IsDeleted = false },
                new AddressType { Id = 6, IsNaturalPersonAddressType = true, IsOrganisationAddressType = false, CreatedDate = defaultDate, IsDeleted = false }
            );
        }
    }
}
