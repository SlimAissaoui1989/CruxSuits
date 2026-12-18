using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class PhoneTypeName : EntityIdentityIntKey
    {
        [MaxLength(2)]
        public string LanguageId { get; set; } = null!;

        [MaxLength(3)]
        public string PhoneTypeId { get; set; } = null!;

        [MaxLength(250)]
        public string Name { get; set; } = null!;

        public PhoneType? PhoneType { get; set; }
    }
}
