using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class Organisation : PersonBase
    {
        [MaxLength(100)]
        public string? AlternateName { get; set; }

        public int OrganisationTypeId { get; set; }


        public OrganisationType? OrganisationType { get; set; }

        public ICollection<OrganisationContact>? Contacts { get; set; }

        public ICollection<OrganisationLegalIdentity>? LegalIdentities { get; set; }
    }
}
