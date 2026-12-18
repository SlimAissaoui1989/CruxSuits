using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class Gender : EntityBase<string>
    {
        [Key, MaxLength(1)]
        public override string Id { get; set; } = null!;


        public ICollection<GenderName>? Names { get; set; }
    }
}
