using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class OrganisationLegalIdentityTypeName : EntityIdentityIntKey
    {
        [MaxLength(2)]
        public string LanguageId { get; set; } = null!;

        [MaxLength(10)]
        public string OrganisationLegalIdentityTypeId { get; set; } = null!;

        [MaxLength(250)]
        public string Name { get; set; } = null!;

        public OrganisationLegalIdentityType? OrganisationLegalIdentityType { get; set; }
    }
}
