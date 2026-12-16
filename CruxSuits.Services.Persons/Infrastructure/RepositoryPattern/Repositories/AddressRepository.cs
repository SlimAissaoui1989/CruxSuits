using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class AddressRepository : PersonEntityRepository<Address, int>, IAddressRepository
    {
        public AddressRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        public Task<List<TResponse>> GetAllForOwnerAsync<TResponse>(Guid ownerId, CancellationToken cancellationToken = default) =>
            GetAllAsync<TResponse>(address => address.PersonBaseId == ownerId, cancellationToken);
    }
}
