using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using System.Linq.Expressions;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public interface IBankAccountTypeRepository : IPersonRepository<BankAccountType, int>
    {
        Task<List<TResult>> GetAllLocalizedAsync<TResult>(
            Expression<Func<BankAccountType, bool>>? predicate, string languageId, CancellationToken cancellationToken = default);

        Task<TResult?> GetByIdOrDefaultLocalizedAsync<TResult>(
            int id, string languageId, CancellationToken cancellationToken = default);
    }
}
