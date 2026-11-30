using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.EFConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class NaturalPersonIdentityConfiguration : IEntityTypeConfiguration<NaturalPersonIdentity>
    {
        public void Configure(EntityTypeBuilder<NaturalPersonIdentity> builder)
        {
            builder.HasIndex(x => x.FullNumber).IsUnique();
            builder.Property(x => x.NaturalPersonId).HasColumnName("PersonId");
            builder.Property(x => x.NaturalPersonIdentityTypeId).HasColumnName("PersonIdentityTypeId");
            builder.Property(x => x.Files)
                .HasJsonGuidCollectionConversion();
        }
    }
}
