using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class BankAccountTypeName : EntityIdentityIntKey
    {
        [MaxLength(2)]
        public string LanguageId { get; set; } = null!;

        public int BankAccountTypeId { get; set; }

        [MaxLength(250)]
        public string Name { get; set; } = null!;

        public BankAccountType? BankAccountType { get; set; }
    }
}
