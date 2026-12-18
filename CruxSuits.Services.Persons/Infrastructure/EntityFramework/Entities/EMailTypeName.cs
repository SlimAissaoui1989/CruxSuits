using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class EMailTypeName : EntityIdentityIntKey
    {
        [MaxLength(2)]
        public string LanguageId { get; set; } = null!;

        public int EMailTypeId { get; set; }

        [MaxLength(250)]
        public string Name { get; set; } = null!;

        public EMailType? EMailType { get; set; }
    }
}
