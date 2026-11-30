using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

public class OrganisationTypeName : EntityBase<int>
{
    [MaxLength(2)]
    public string LanguageId { get; set; } = null!;

    [MaxLength(250)]
    public string Name { get; set; } = null!;

    public int OrganisationTypeId { get; set; }

    public OrganisationType? OrganisationType { get; set; }
}
