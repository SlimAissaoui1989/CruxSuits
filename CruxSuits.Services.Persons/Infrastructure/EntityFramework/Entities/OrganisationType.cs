using System.ComponentModel.DataAnnotations;
using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

public class OrganisationType : SoftDeletedEntityIdentityIntKey
{
    public ICollection<OrganisationTypeName> Names { get; set; } = [];
}
