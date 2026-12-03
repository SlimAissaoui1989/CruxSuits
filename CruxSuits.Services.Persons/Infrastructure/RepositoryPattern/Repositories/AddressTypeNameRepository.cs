using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class AddressTypeNameRepository : PersonEntityRepository<AddressTypeName, int>, IAddressTypeNameRepository
    {
        public AddressTypeNameRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }
    }
}
