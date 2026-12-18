using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.Metrics;
using System.Reflection;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

public class NaturalPerson : PersonBase
{
    [MaxLength(100)]
    public string FirstName { get; set; } = null!;

    [MaxLength(100)]
    public string LastName { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    [MaxLength(11)]
    public string? BirthLocalityId { get; set; }

    [MaxLength(1)]
    public string? GenderId { get; set; }

    [MaxLength(2)]
    public string? NationalityId { get; set; }

    public Guid? NaturalPersonFiscalProfileId { get; set; }

    public bool HasFiscalIdentity { get; set; }


    public Gender? Gender { get; set; }

    public NaturalPersonFiscalProfile? FiscalProfile { get; set; }

    public ICollection<NaturalPersonIdentity>? NaturalPersonIdentities { get; set; }

    public ICollection<OrganisationContact>? OrganisationContacts { get; set; }
}
