using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using System.Threading;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public interface ICountryRepository : IReferenceDataEntityRepository<Country, string>
    {
        Task<List<TResult>> GetAllLocalizedAsync<TResult>(string languageId, CancellationToken cancellationToken = default);
    }
}
