using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class AddressTypeNameConfiguration : IEntityTypeConfiguration<AddressTypeName>
    {
        public void Configure(EntityTypeBuilder<AddressTypeName> builder)
        {
            builder.ToTable("AddressTypeNames");

            builder.HasIndex(name => new { name.AddressTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.AddressType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.AddressTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new AddressTypeName { Id = 1, AddressTypeId = 1, LanguageId = "en", Name = "Registered Office" },
                new AddressTypeName { Id = 2, AddressTypeId = 1, LanguageId = "fr", Name = "Siège social" },
                new AddressTypeName { Id = 3, AddressTypeId = 1, LanguageId = "ar", Name = "المكتب المسجل" },
                new AddressTypeName { Id = 4, AddressTypeId = 2, LanguageId = "en", Name = "Billing" },
                new AddressTypeName { Id = 5, AddressTypeId = 2, LanguageId = "fr", Name = "Facturation" },
                new AddressTypeName { Id = 6, AddressTypeId = 2, LanguageId = "ar", Name = "الفوترة" },
                new AddressTypeName { Id = 7, AddressTypeId = 3, LanguageId = "en", Name = "Shipping" },
                new AddressTypeName { Id = 8, AddressTypeId = 3, LanguageId = "fr", Name = "Expédition" },
                new AddressTypeName { Id = 9, AddressTypeId = 3, LanguageId = "ar", Name = "الشحن" },
                new AddressTypeName { Id = 10, AddressTypeId = 4, LanguageId = "en", Name = "Home" },
                new AddressTypeName { Id = 11, AddressTypeId = 4, LanguageId = "fr", Name = "Domicile" },
                new AddressTypeName { Id = 12, AddressTypeId = 4, LanguageId = "ar", Name = "المنزل" },
                new AddressTypeName { Id = 13, AddressTypeId = 5, LanguageId = "en", Name = "Work" },
                new AddressTypeName { Id = 14, AddressTypeId = 5, LanguageId = "fr", Name = "Travail" },
                new AddressTypeName { Id = 15, AddressTypeId = 5, LanguageId = "ar", Name = "العمل" },
                new AddressTypeName { Id = 16, AddressTypeId = 6, LanguageId = "en", Name = "Mailing" },
                new AddressTypeName { Id = 17, AddressTypeId = 6, LanguageId = "fr", Name = "Adresse postale" },
                new AddressTypeName { Id = 18, AddressTypeId = 6, LanguageId = "ar", Name = "العنوان البريدي" }
            );
        }
    }
}
