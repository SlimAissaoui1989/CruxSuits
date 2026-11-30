using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class NaturalPersonIdentity : EntityIdentityIntKey
    {
        [MaxLength(100)]
        public string FullNumber { get; set; } = null!;

        [MaxLength(80)]
        public string Number { get; set; } = null!;

        public Guid? NaturalPersonId { get; set; }

        public string NaturalPersonIdentityTypeId { get; set; } = null!;

        public DateOnly IssuedDate { get; set; }

        public DateOnly? ExpiredDate { get; set; }

        public bool IsExpired { get; set; }


        public NaturalPerson? NaturalPerson { get; set; }

        [ForeignKey(nameof(NaturalPersonIdentityTypeId))]
        public NaturalPersonIdentityType? NaturalPersonIdentityType { get; set; }

        public ICollection<Guid>? Files { get; set; }
    }
}
