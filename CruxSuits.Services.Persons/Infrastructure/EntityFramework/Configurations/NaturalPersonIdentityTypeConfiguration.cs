using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class NaturalPersonIdentityTypeConfiguration : IEntityTypeConfiguration<NaturalPersonIdentityType>
    {
        public void Configure(EntityTypeBuilder<NaturalPersonIdentityType> builder)
        {
            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new NaturalPersonIdentityType { Id = "PASS", CreatedDate = defaultDate, IsDeleted = false },
                new NaturalPersonIdentityType { Id = "ID", CreatedDate = defaultDate, IsDeleted = false },
                new NaturalPersonIdentityType { Id = "DL", CreatedDate = defaultDate, IsDeleted = false },
                new NaturalPersonIdentityType { Id = "RC", CreatedDate = defaultDate, IsDeleted = false }
                );
        }
    }
}
