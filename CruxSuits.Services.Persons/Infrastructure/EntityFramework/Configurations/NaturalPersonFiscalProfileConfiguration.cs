using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.EFConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations;

internal class NaturalPersonFiscalProfileConfiguration : IEntityTypeConfiguration<NaturalPersonFiscalProfile>
{
    public void Configure(EntityTypeBuilder<NaturalPersonFiscalProfile> builder)
    {
        builder.Property(profile => profile.TaxIdentificationNumber).IsRequired();

        builder.Property(profile => profile.Files)
            .HasJsonGuidCollectionConversion();

        builder.HasOne(profile => profile.NaturalPerson)
            .WithOne(person => person.FiscalProfile)
            .HasForeignKey<NaturalPerson>(person => person.NaturalPersonFiscalProfileId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
