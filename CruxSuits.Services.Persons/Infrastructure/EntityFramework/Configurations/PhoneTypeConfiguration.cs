using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class PhoneTypeConfiguration : IEntityTypeConfiguration<PhoneType>
    {
        public void Configure(EntityTypeBuilder<PhoneType> builder)
        {
            DateTime now = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new PhoneType { Id = "Mob", CreatedDate = now, IsDeleted = false },
                new PhoneType { Id = "Hom", CreatedDate = now, IsDeleted = false },
                new PhoneType { Id = "Wrk", CreatedDate = now, IsDeleted = false },
                new PhoneType { Id = "Fax", CreatedDate = now, IsDeleted = false }
                );
        }
    }
}
