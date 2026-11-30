namespace CruxSuits.Services.Shared.ServiceClients
{
    public interface IReferenceDatasClient
    {
        Task<bool> CountryExistsAsync(string countryId, CancellationToken cancellationToken);
        Task<bool> LocalityExistsAsync(string localityId, CancellationToken cancellationToken);
        Task<string?> GetLocalityNameAsync(string localityId, string languageId, CancellationToken cancellationToken);
    }
}
