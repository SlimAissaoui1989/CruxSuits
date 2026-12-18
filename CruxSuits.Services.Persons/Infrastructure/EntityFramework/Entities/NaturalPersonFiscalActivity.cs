using System.ComponentModel.DataAnnotations;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class NaturalPersonFiscalActivity
    {
        [MaxLength(250)]
        public string Activity { get; set; } = null!;

        public DateOnly StartDate { get; set; }
    }
}
