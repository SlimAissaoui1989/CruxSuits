using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using CruxSuits.Services.Shared.EFConversion;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class BankAccountConfiguration : IEntityTypeConfiguration<BankAccount>
    {
        public void Configure(EntityTypeBuilder<BankAccount> builder)
        {
            builder.HasIndex(i => i.Iban).IsUnique();

            builder.HasOne(account => account.BankAccountType)
                .WithMany()
                .HasForeignKey(account => account.BankAccountTypeId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Property(x => x.Files)
                .HasJsonGuidCollectionConversion();
        }
    }
}
