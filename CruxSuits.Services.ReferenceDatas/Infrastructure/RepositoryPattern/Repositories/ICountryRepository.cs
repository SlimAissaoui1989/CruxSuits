using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;
using System.Threading;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public interface ICountryRepository : IReferenceDataEntityRepository<Country, string>
    {
        Task<List<TResult>> GetAllLocalizedAsync<TResult>(string languageId, CancellationToken cancellationToken = default);
        Task<bool> IsAlpha3CodeAssignedToAnotherCountryAsync(string countryId, string alpha3Code, CancellationToken cancellationToken = default);
        Task<bool> IsNumericCodeAssignedToAnotherCountryAsync(string countryId, string numericCode, CancellationToken cancellationToken = default);
    }
}
