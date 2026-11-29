using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;
using System.Reflection;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class Person : PersonBase
    {
        [MaxLength(100)]
        public string FirstName { get; set; } = null!;

        [MaxLength(100)]
        public string LastName { get; set; } = null!;

        public DateOnly? BirthDate { get; set; }

        [MaxLength(11)]
        public string? BirthLocalityId { get; set; }

        public string? GenderId { get; set; }

        [MaxLength(2)]
        public string? NationalityId { get; set; }


        public Gender? Gender { get; set; }

        public ICollection<PersonIdentity>? PersonIdentities { get; set; }

        public ICollection<CompanyContact>? CompanyResponsibilities { get; set; }
    }
}
