using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class EMailType : SoftDeletedEntityIdentityIntKey
    {
        public bool IsNaturalPersonEMailType { get; set; }

        public bool IsOrganisationEMailType { get; set; }

        public ICollection<EMailTypeName>? Names { get; set; }
    }
}
