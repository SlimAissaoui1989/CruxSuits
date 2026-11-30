using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using NaturalPersonEntity = CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities.NaturalPerson;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    public class NaturalPersonConfiguration : IEntityTypeConfiguration<NaturalPersonEntity>
    {
        public void Configure(EntityTypeBuilder<NaturalPersonEntity> builder)
        {
            builder.HasData(
                new NaturalPersonEntity
                {
                    FirstName = Shared.SharedValues.SuperAdminFirstName,
                    LastName = Shared.SharedValues.SuperAdminLastName,
                    DisplayName = Shared.SharedValues.SuperAdminFullName,
                    Id = Shared.SharedValues.SuperAdminUserId,
                    CreatedDate = Shared.SharedValues.DefaultCreatedDate,
                    IsDeleted = false,
                });
        }
    }
}
