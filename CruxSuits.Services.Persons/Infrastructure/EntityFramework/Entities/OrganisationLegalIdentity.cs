using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class OrganisationLegalIdentity : EntityIdentityIntKey
    {
        [MaxLength(100)]
        public string FullNumber { get; set; } = null!;

        [MaxLength(80)]
        public string Number { get; set; } = null!;

        public Guid OrganisationId { get; set; }

        public string OrganisationLegalIdentityTypeId { get; set; } = null!;

        public DateOnly? IssuedDate { get; set; }

        public DateOnly? ExpiredDate { get; set; }

        public bool? IsExpired { get; set; }


        public Organisation? Organisation { get; set; }

        [ForeignKey(nameof(OrganisationLegalIdentityTypeId))]
        public OrganisationLegalIdentityType? OrganisationLegalIdentityType { get; set; }

        public ICollection<Guid>? Files { get; set; }
    }
}
