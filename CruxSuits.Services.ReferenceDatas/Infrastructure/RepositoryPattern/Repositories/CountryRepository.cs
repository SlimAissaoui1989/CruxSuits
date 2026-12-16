using AutoMapper;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using AutoMapper.QueryableExtensions;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public class CountryRepository : ReferenceDataEntityRepository<Country, string>, ICountryRepository
    {
        public CountryRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }

        public Task<bool> IsAlpha3CodeAssignedToAnotherCountryAsync(
            string countryId, string alpha3Code, CancellationToken cancellationToken = default) =>
            DbSet.AnyAsync(country => country.Id != countryId && country.Alpha3Code == alpha3Code, cancellationToken);

        public Task<bool> IsNumericCodeAssignedToAnotherCountryAsync(
            string countryId, string numericCode, CancellationToken cancellationToken = default) =>
            DbSet.AnyAsync(country => country.Id != countryId && country.NumericCode == numericCode, cancellationToken);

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
