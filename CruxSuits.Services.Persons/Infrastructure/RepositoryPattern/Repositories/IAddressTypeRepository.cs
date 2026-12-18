using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using System.Linq.Expressions;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public interface IAddressTypeRepository : IPersonRepository<AddressType, int>
    {
        Task<List<TResult>> GetAllLocalizedAsync<TResult>(Expression<Func<AddressType, bool>>? predicate, string languageId, CancellationToken cancellationToken = default);
        Task<TResult?> GetByIdOrDefaultLocalizedAsync<TResult>(int id, string languageId, CancellationToken cancellationToken = default);
    }
}
