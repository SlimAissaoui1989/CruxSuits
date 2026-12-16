using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public interface IAddressRepository : IPersonRepository<Address, int>
    {
        Task<List<TResponse>> GetAllForOwnerAsync<TResponse>(Guid ownerId, CancellationToken cancellationToken = default);
    }
}
