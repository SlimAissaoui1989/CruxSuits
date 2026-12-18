using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class GenderName : EntityIdentityIntKey
    {
        [MaxLength(2)]
        public string LanguageId { get; set; } = null!;

        [MaxLength(1)]
        public string GenderId { get; set; } = null!;

        [MaxLength(250)]
        public string Name { get; set; } = null!;

        public Gender? Gender { get; set; }
    }
}
