namespace CruxSuits.Services.Shared.ServiceClients;

public interface IIdentityClient
{
    Task<string> GetServiceAccessTokenAsync(string scope, CancellationToken cancellationToken);
}
