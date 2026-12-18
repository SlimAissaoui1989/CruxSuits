using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

public class NaturalPersonFiscalProfile : Entity<Guid>
{
    [MaxLength(100)]
    public string TaxIdentificationNumber { get; set; } = null!;

    [MaxLength(2)]
    public string? CountryId { get; set; }

    [MaxLength(10)]
    public string? VatCode { get; set; }

    [MaxLength(10)]
    public string? CategoryCode { get; set; }

    [MaxLength(20)]
    public string? SecondaryEstablishmentNumber { get; set; }

    [MaxLength(250)]
    public string? RegisteredName { get; set; }

    [MaxLength(500)]
    public string? FiscalAddress { get; set; }

    [MaxLength(250)]
    public string? PrimaryActivity { get; set; }

    public DateOnly? ActivityStartDate { get; set; }

    [MaxLength(500)]
    public string? ActivityDescription { get; set; }

    [MaxLength(250)]
    public string? IssuingTaxOffice { get; set; }

    public DateOnly? IssuedDate { get; set; }


    public ICollection<Guid>? Files { get; set; }

    public NaturalPerson? NaturalPerson { get; set; }
}
