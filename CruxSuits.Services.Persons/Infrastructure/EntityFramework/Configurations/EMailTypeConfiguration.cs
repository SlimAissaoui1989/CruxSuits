using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class EMailTypeConfiguration : IEntityTypeConfiguration<EMailType>
    {
        public void Configure(EntityTypeBuilder<EMailType> builder)
        {
            builder.ToTable("EMailTypes");

            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new EMailType { Id = 1, IsNaturalPersonEMailType = true, IsOrganisationEMailType = false, CreatedDate = defaultDate, IsDeleted = false },
                new EMailType { Id = 2, IsNaturalPersonEMailType = true, IsOrganisationEMailType = true, CreatedDate = defaultDate, IsDeleted = false },
                new EMailType { Id = 3, IsNaturalPersonEMailType = false, IsOrganisationEMailType = true, CreatedDate = defaultDate, IsDeleted = false },
                new EMailType { Id = 4, IsNaturalPersonEMailType = false, IsOrganisationEMailType = true, CreatedDate = defaultDate, IsDeleted = false }
            );
        }
    }
}
