using CruxSuits.Shared.Validation;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Shared.DTOs.Persons.NaturalPerson;

public sealed record UpdateNaturalPersonRequest
{
    [Required, MaxLength(100)]
    [PersonName]
    public string FirstName { get; set; } = null!;

    [Required, MaxLength(100)]
    [PersonName]
    public string LastName { get; set; } = null!;

    public DateOnly? BirthDate { get; set; }

    [MaxLength(11)]
    public string? BirthLocalityId { get; set; }

    public string? GenderId { get; set; }

    [MaxLength(2)]
    public string? NationalityId { get; set; }
}
