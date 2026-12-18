using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;
using System.Net;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public abstract class PersonBase : SoftDeleteEntity<Guid>
    {

        [StringLength(250)]
        public string DisplayName { get; set; } = null!;


        public ICollection<Address>? Addresses { get; set; }

        public ICollection<Phone>? Phones { get; set; }

        public ICollection<EMail>? Emails { get; set; }

        public ICollection<BankAccount>? BankAccounts { get; set; }

        public ICollection<Website>? Websites { get; set; }

        public ICollection<Guid>? FileIds { get; set; }
    }
}
