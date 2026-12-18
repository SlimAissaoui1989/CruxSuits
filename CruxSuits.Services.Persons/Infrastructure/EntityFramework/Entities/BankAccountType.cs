using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class BankAccountType : SoftDeletedEntityIdentityIntKey
    {
        public bool IsNaturalPersonBankAccountType { get; set; }

        public bool IsOrganisationBankAccountType { get; set; }

        public ICollection<BankAccountTypeName>? Names { get; set; }
    }
}
