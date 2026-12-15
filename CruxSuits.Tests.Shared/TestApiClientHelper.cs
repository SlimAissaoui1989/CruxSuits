using System.Text.Json;
using System.Net.Http.Json;
using Xunit;

namespace CruxSuits.Tests.Shared;

public static class TestApiClientHelper
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = null
    };

    // Sets authentication on this request so tests can share a client without changing its defaults.
    // The caller owns and disposes the request and returned response.
    public static Task<HttpResponseMessage> SendAsync(
        this HttpClient client,
        HttpRequestMessage request,
        TestAuthenticationMode authenticationMode)
    {
        ArgumentNullException.ThrowIfNull(client);
        ArgumentNullException.ThrowIfNull(request);

        var mode = authenticationMode.ToString();

        request.Headers.Remove(TestAuthenticationHandler.AuthenticationModeHeader);
        request.Headers.Add(TestAuthenticationHandler.AuthenticationModeHeader, mode);

        return client.SendAsync(request, TestContext.Current.CancellationToken);
    }

    public static Task<HttpResponseMessage> GetAsync(
        this HttpClient client,
        string requestUri,
        TestAuthenticationMode authenticationMode) =>
        SendAsync(client, new HttpRequestMessage(HttpMethod.Get, requestUri), authenticationMode);

    public static async Task<TResult?> GetAsJsonAsync<TResult>(
        this HttpClient client,
        string requestUri,
        TestAuthenticationMode authenticationMode)
    {
        using var response = await GetAsync(client, requestUri, authenticationMode);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResult>(TestContext.Current.CancellationToken);
    }

    public static Task<HttpResponseMessage> PostAsync<TContent>(
        this HttpClient client,
        string requestUri,
        TContent content,
        TestAuthenticationMode authenticationMode) =>
        SendAsync(client, new HttpRequestMessage(HttpMethod.Post, requestUri)
        {
            Content = JsonContent.Create(content, options: JsonOptions)
        }, authenticationMode);

    public static async Task<TResult?> PostAsJsonAsync<TContent, TResult>(
        this HttpClient client,
        string requestUri,
        TContent content,
        TestAuthenticationMode authenticationMode)
    {
        using var response = await PostAsync(client, requestUri, content, authenticationMode);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResult>(TestContext.Current.CancellationToken);
    }

    public static Task<HttpResponseMessage> PutAsync<TContent>(
        this HttpClient client,
        string requestUri,
        TContent content,
        TestAuthenticationMode authenticationMode) =>
        SendAsync(client, new HttpRequestMessage(HttpMethod.Put, requestUri)
        {
            Content = JsonContent.Create(content, options: JsonOptions)
        }, authenticationMode);

    public static async Task<TResult?> PutAsJsonAsync<TContent, TResult>(
        this HttpClient client,
        string requestUri,
        TContent content,
        TestAuthenticationMode authenticationMode)
    {
        using var response = await PutAsync(client, requestUri, content, authenticationMode);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResult>(TestContext.Current.CancellationToken);
    }

    public static Task<HttpResponseMessage> DeleteAsync(
        this HttpClient client,
        string requestUri,
        TestAuthenticationMode authenticationMode) =>
        SendAsync(client, new HttpRequestMessage(HttpMethod.Delete, requestUri), authenticationMode);
}
