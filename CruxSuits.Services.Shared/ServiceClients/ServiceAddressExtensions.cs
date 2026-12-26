using System.Diagnostics.CodeAnalysis;
using Microsoft.Extensions.Configuration;

namespace CruxSuits.Services.Shared.ServiceClients;

public static class ServiceAddressExtensions
{
    public static Uri GetBaseAddress(this IConfiguration configuration, string configurationKey)
    {
        if (!TryGetEndpoint(configuration[configurationKey], out var address))
            throw new InvalidOperationException($"{configurationKey} must be an absolute HTTPS URL or a loopback HTTP URL.");

        return new Uri(address.AbsoluteUri.TrimEnd('/') + "/");
    }

    public static bool TryGetEndpoint(string? value, [NotNullWhen(true)] out Uri? endpoint)
    {
        if (Uri.TryCreate(value, UriKind.Absolute, out var address) && IsValidEndpoint(address))
        {
            endpoint = address;
            return true;
        }

        endpoint = null;
        return false;
    }

    public static bool IsValidEndpoint(Uri? endpoint) =>
        endpoint is { IsAbsoluteUri: true }
        && (endpoint.Scheme == Uri.UriSchemeHttps || (endpoint.IsLoopback && endpoint.Scheme == Uri.UriSchemeHttp))
        && endpoint.UserInfo.Length == 0 && endpoint.Query.Length == 0 && endpoint.Fragment.Length == 0;
}
