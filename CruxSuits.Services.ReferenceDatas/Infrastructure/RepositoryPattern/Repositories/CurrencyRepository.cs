using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public class CurrencyRepository : ReferenceDataEntityRepository<Currency, string>, ICurrencyRepository
    {
        public CurrencyRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }

        public async Task<List<TResult>> GetAllLocalizedAsync<TResult>(
            string languageId,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .AsNoTracking()
                .ProjectTo<TResult>(
                    ProjectionMapper.ConfigurationProvider,
                    new { requestedLanguageId = languageId })
                .ToListAsync(cancellationToken);
        }
    }
}
