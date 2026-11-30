using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

using CruxSuits.Services.Shared.EFConversion;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class NaturalPersonIdentityTypeConfiguration : IEntityTypeConfiguration<NaturalPersonIdentityType>
    {
        public void Configure(EntityTypeBuilder<NaturalPersonIdentityType> builder)
        {
            builder.Property(x => x.Names)
                .HasJsonLongCollectionConversion();

            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new NaturalPersonIdentityType { Id = "PASS", Names = new long[] { 1291, 1292, 1293 }, CreatedDate = defaultDate, IsDeleted = false },
                new NaturalPersonIdentityType { Id = "ID", Names = new long[] { 1294, 1295, 1296 }, CreatedDate = defaultDate, IsDeleted = false },
                new NaturalPersonIdentityType { Id = "DL", Names = new long[] { 1297, 1298, 1299 }, CreatedDate = defaultDate, IsDeleted = false },
                new NaturalPersonIdentityType { Id = "RC", Names = new long[] { 1300, 1301, 1302 }, CreatedDate = defaultDate, IsDeleted = false }
                );
        }
    }
}
