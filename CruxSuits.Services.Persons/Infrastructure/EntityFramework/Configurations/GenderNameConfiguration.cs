using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class GenderNameConfiguration : IEntityTypeConfiguration<GenderName>
    {
        public void Configure(EntityTypeBuilder<GenderName> builder)
        {
            builder.ToTable("GenderNames");

            builder.HasIndex(name => new { name.GenderId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.Gender)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.GenderId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new GenderName { Id = 1, GenderId = "M", LanguageId = "en", Name = "Male" },
                new GenderName { Id = 2, GenderId = "M", LanguageId = "fr", Name = "Masculin" },
                new GenderName { Id = 3, GenderId = "M", LanguageId = "ar", Name = "ذكر" },
                new GenderName { Id = 4, GenderId = "F", LanguageId = "en", Name = "Female" },
                new GenderName { Id = 5, GenderId = "F", LanguageId = "fr", Name = "Féminin" },
                new GenderName { Id = 6, GenderId = "F", LanguageId = "ar", Name = "أنثى" }
            );
        }
    }
}
