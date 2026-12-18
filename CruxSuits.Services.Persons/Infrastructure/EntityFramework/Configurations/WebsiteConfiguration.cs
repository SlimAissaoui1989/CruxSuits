using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class WebsiteConfiguration : IEntityTypeConfiguration<Website>
    {
        public void Configure(EntityTypeBuilder<Website> builder)
        {
            builder.ToTable("Websites");

            builder.Property(website => website.Url).IsRequired();

            builder.HasOne(website => website.PersonBase)
                .WithMany(person => person.Websites)
                .HasForeignKey(website => website.PersonBaseId);
        }
    }
}
