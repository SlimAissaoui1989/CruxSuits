using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationTypeConfiguration : IEntityTypeConfiguration<OrganisationType>
    {
        public void Configure(EntityTypeBuilder<OrganisationType> builder)
        {
            builder.ToTable("OrganisationTypes");

            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new OrganisationType { Id = 1, CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationType { Id = 2, CreatedDate = defaultDate, IsDeleted = false },
                new OrganisationType { Id = 3, CreatedDate = defaultDate, IsDeleted = false }
            );
        }
    }
}
