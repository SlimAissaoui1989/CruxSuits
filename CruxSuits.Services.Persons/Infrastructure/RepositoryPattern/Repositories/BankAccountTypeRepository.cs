using AutoMapper;
using CruxSuits.Services.Persons.Infrastructure.EntityFramework.Entities;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace CruxSuits.Services.Persons.Infrastructure.RepositoryPattern.Repositories
{
    public class BankAccountTypeRepository : PersonEntityRepository<BankAccountType, int>, IBankAccountTypeRepository
    {
        public BankAccountTypeRepository(IPersonUnitOfWork unitOfWork, IMapper mapper) : base(unitOfWork, mapper)
        {
        }

        public async Task<List<TResult>> GetAllLocalizedAsync<TResult>(
            Expression<Func<BankAccountType, bool>>? predicate, string languageId, CancellationToken cancellationToken = default)
        {
            var query = DbSet.AsNoTracking().Where(type => !type.IsDeleted);
            if (predicate is not null)
                query = query.Where(predicate);

            return await query.ProjectTo<TResult>(ProjectionMapper.ConfigurationProvider,
                new { requestedLanguageId = languageId }).ToListAsync(cancellationToken);
        }

        public async Task<TResult?> GetByIdOrDefaultLocalizedAsync<TResult>(
            int id, string languageId, CancellationToken cancellationToken = default)
        {
            return await DbSet.AsNoTracking()
                .Where(type => type.Id == id && !type.IsDeleted)
                .ProjectTo<TResult>(ProjectionMapper.ConfigurationProvider,
                    new { requestedLanguageId = languageId })
                .SingleOrDefaultAsync(cancellationToken);
        }
    }
}
