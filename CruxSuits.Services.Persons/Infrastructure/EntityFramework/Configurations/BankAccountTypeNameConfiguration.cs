using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class BankAccountTypeNameConfiguration : IEntityTypeConfiguration<BankAccountTypeName>
    {
        public void Configure(EntityTypeBuilder<BankAccountTypeName> builder)
        {
            builder.ToTable("BankAccountTypeNames");

            builder.HasIndex(name => new { name.BankAccountTypeId, name.LanguageId })
                .IsUnique();

            builder.HasOne(name => name.BankAccountType)
                .WithMany(type => type.Names)
                .HasForeignKey(name => name.BankAccountTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new BankAccountTypeName { Id = 1, BankAccountTypeId = 1, LanguageId = "en", Name = "Current account" },
                new BankAccountTypeName { Id = 2, BankAccountTypeId = 1, LanguageId = "fr", Name = "Compte courant" },
                new BankAccountTypeName { Id = 3, BankAccountTypeId = 1, LanguageId = "ar", Name = "حساب جاري" },
                new BankAccountTypeName { Id = 4, BankAccountTypeId = 2, LanguageId = "en", Name = "Savings account" },
                new BankAccountTypeName { Id = 5, BankAccountTypeId = 2, LanguageId = "fr", Name = "Compte d'épargne" },
                new BankAccountTypeName { Id = 6, BankAccountTypeId = 2, LanguageId = "ar", Name = "حساب توفير" },
                new BankAccountTypeName { Id = 7, BankAccountTypeId = 3, LanguageId = "en", Name = "Business account" },
                new BankAccountTypeName { Id = 8, BankAccountTypeId = 3, LanguageId = "fr", Name = "Compte professionnel" },
                new BankAccountTypeName { Id = 9, BankAccountTypeId = 3, LanguageId = "ar", Name = "حساب أعمال" },
                new BankAccountTypeName { Id = 10, BankAccountTypeId = 4, LanguageId = "en", Name = "Joint account" },
                new BankAccountTypeName { Id = 11, BankAccountTypeId = 4, LanguageId = "fr", Name = "Compte joint" },
                new BankAccountTypeName { Id = 12, BankAccountTypeId = 4, LanguageId = "ar", Name = "حساب مشترك" }
            );
        }
    }
}
