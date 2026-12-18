using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Configurations
{
    internal class BankAccountTypeConfiguration : IEntityTypeConfiguration<BankAccountType>
    {
        public void Configure(EntityTypeBuilder<BankAccountType> builder)
        {
            builder.ToTable("BankAccountTypes");

            DateTime defaultDate = Shared.SharedValues.DefaultCreatedDate;

            builder.HasData(
                new BankAccountType { Id = 1, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true, CreatedDate = defaultDate, IsDeleted = false },
                new BankAccountType { Id = 2, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = true, CreatedDate = defaultDate, IsDeleted = false },
                new BankAccountType { Id = 3, IsNaturalPersonBankAccountType = false, IsOrganisationBankAccountType = true, CreatedDate = defaultDate, IsDeleted = false },
                new BankAccountType { Id = 4, IsNaturalPersonBankAccountType = true, IsOrganisationBankAccountType = false, CreatedDate = defaultDate, IsDeleted = false }
            );
        }
    }
}
