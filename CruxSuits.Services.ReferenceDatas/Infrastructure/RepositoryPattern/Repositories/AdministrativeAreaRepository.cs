using AutoMapper;
using System.Linq.Expressions;
using AutoMapper.QueryableExtensions;
using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using Microsoft.EntityFrameworkCore;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public class AdministrativeAreaRepository : ReferenceDataEntityRepository<AdministrativeArea, string>, IAdministrativeAreaRepository
    {
        public AdministrativeAreaRepository(IReferenceDataUnitOfWork unitOfWork, IMapper mapper)
            : base(unitOfWork, mapper)
        {
        }

        public string BuildId(string countryId, string areaCode) => $"{countryId}-{areaCode}";

        public override Task<AdministrativeArea> AddAsync(AdministrativeArea entity, CancellationToken cancellationToken = default)
        {
            entity.Id = BuildId(entity.CountryId, entity.Code);
            return base.AddAsync(entity, cancellationToken);
        }

        public Task<bool> ExistsIncludingDeletedAsync(
            string countryId, string areaCode, CancellationToken cancellationToken = default) =>
            DbSet.IgnoreQueryFilters().AnyAsync(
                area => area.CountryId == countryId && area.Code == areaCode,
                cancellationToken);


        public async Task<List<TResult>> GetAllLocalizedAsync<TResult>(
            Expression<Func<AdministrativeArea, bool>> predicate,
            string languageId,
            CancellationToken cancellationToken = default)
        {
            return await DbSet
                .AsNoTracking()
                .Where(predicate)
                .ProjectTo<TResult>(
                    ProjectionMapper.ConfigurationProvider,
                    new { requestedLanguageId = languageId })
                .ToListAsync(cancellationToken);
        }
    }

}
