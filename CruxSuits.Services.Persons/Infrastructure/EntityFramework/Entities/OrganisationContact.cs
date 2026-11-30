using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class OrganisationContact: EntityIdentityIntKey
    {
        public Guid NaturalPersonId { get; set; }

        public Guid OrganisationId { get; set; }

        [MaxLength(100)]
        public string? JobTitle { get; set; }

        [MaxLength(100)]
        public string? Department { get; set; }

        [MaxLength(255)]
        public string? Note { get; set; }

        public bool IsResponsible { get; set; }


        public NaturalPerson? NaturalPerson { get; set; }

        public Organisation? Organisation { get; set; }
    }
}
