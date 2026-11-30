using CruxIT.Library.DataToolkit.EntityFramework.BaseTypes;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.Metrics;

namespace CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities
{
    public class Address : EntityIdentityIntKey
    {
        [MaxLength(250)]
        public string AddressString { get; set; } = null!;

        [MaxLength(10)]
        public string PostalCode { get; set; } = null!;

        public string LocalityId { get; set; } = null!;

        public Guid PersonBaseId { get; set; }

        public int? AddressTypeId { get; set; }

        [MaxLength(255)]
        public string? Note { get; set; }

        public PersonBase? PersonBase { get; set; }

        public AddressType? AddressType { get; set; }
    }
}
