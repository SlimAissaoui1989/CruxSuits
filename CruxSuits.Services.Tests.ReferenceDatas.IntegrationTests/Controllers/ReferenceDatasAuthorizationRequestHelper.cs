using System.Net.Http.Json;
using System.Text.Json;
using CruxSuits.Tests.Shared;

namespace CruxSuits.Services.ReferenceDatas.Tests.IntegrationTests.Controllers;

internal static class ReferenceDatasAuthorizationRequestHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNamingPolicy = null };

    public static async Task<HttpResponseMessage> SendAsync(
        HttpClient client,
        string method,
        string url,
        TestAuthenticationMode authenticationMode,
        object? body = null,
        string? acceptLanguage = null)
    {
        using var request = new HttpRequestMessage(new HttpMethod(method), url);
        if (body is not null)
        {
            request.Content = JsonContent.Create(body, body.GetType(), options: JsonOptions);
        }

        if (acceptLanguage is not null)
        {
            request.Headers.TryAddWithoutValidation("Accept-Language", acceptLanguage);
        }

        return await client.SendAsync(request, authenticationMode);
    }
}
