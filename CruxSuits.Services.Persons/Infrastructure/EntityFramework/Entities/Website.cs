using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class Website : EntityIdentityIntKey
    {
        [MaxLength(2048)]
        public string Url { get; set; } = null!;

        public Guid PersonBaseId { get; set; }

        [MaxLength(255)]
        public string? Note { get; set; }

        public PersonBase? PersonBase { get; set; }
    }
}
