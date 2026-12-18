using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class BankAccount : EntityIdentityIntKey
    {
        [MaxLength(20)]
        public string Iban { get; set; } = null!;

        [MaxLength(50)]
        public string BankName { get; set; } = null!;

        public int CountryId { get; set; }

        public Guid PersonBaseId { get; set; }

        public int? BankAccountTypeId { get; set; }


        public PersonBase? PersonBase { get; set; }

        public BankAccountType? BankAccountType { get; set; }

        public ICollection<Guid>? Files { get; set; }
    }
}
