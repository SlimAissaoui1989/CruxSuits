using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class OrganisationContactConfiguration : IEntityTypeConfiguration<OrganisationContact>
    {
        public void Configure(EntityTypeBuilder<OrganisationContact> builder)
        {
            builder.HasIndex(x => new { x.NaturalPersonId, x.OrganisationId });
            builder.Property(x => x.NaturalPersonId).HasColumnName("PersonId");
            builder.Property(x => x.OrganisationId).HasColumnName("CompanyId");
        }
    }
}
