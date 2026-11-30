using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class AddressType : SoftDeletedEntityIdentityIntKey
    {
        public bool IsNaturalPersonAddressType { get; set; }

        public bool IsOrganisationAddressType { get; set; }

        public ICollection<AddressTypeName>? Names { get; set; }
    }
}
