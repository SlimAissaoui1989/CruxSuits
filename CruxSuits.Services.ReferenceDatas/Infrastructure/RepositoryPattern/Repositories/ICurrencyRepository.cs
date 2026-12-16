using CruxSuits.Services.ReferenceDatas.Infrastructure.EntityFramework.Entities;

namespace CruxSuits.Services.ReferenceDatas.Infrastructure.RepositoryPattern.Repositories
{
    public interface ICurrencyRepository : IReferenceDataEntityRepository<Currency, string>
    {
        Task<List<TResult>> GetAllLocalizedAsync<TResult>(string languageId, CancellationToken cancellationToken = default);
        Task<bool> IsNumericCodeAssignedToAnotherCurrencyAsync(string currencyId, string numericCode, CancellationToken cancellationToken = default);
    }
}
