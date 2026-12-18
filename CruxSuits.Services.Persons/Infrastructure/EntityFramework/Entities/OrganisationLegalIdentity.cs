using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class OrganisationLegalIdentity : EntityIdentityIntKey
    {
        [MaxLength(100)]
        public string IdentificationNumber { get; set; } = null!;

        [MaxLength(2)]
        public string CountryId { get; set; } = null!;

        [MaxLength(250)]
        public string? IssuingAuthority { get; set; }

        public Guid OrganisationId { get; set; }

        public string OrganisationLegalIdentityTypeId { get; set; } = null!;

        public DateOnly? IssueDate { get; set; }

        public DateOnly? ExpirationDate { get; set; }

        [NotMapped]
        public bool IsExpired => ExpirationDate.HasValue && ExpirationDate.Value < DateOnly.FromDateTime(DateTime.UtcNow);

        public bool IsRevoked { get; set; }

        [MaxLength(255)]
        public string? Note { get; set; }


        public Organisation? Organisation { get; set; }

        [ForeignKey(nameof(OrganisationLegalIdentityTypeId))]
        public OrganisationLegalIdentityType? OrganisationLegalIdentityType { get; set; }

        public ICollection<Guid>? Files { get; set; }
    }
}
