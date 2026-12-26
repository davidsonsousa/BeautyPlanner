using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using BeautyPlanner.Web.Auth;

namespace BeautyPlanner.Web.Client;

/// <summary>Attaches the current user's bearer token (from the session) to outgoing API requests.</summary>
public class BearerTokenHandler : DelegatingHandler
{
    private readonly ITokenProvider _tokenProvider;

    public BearerTokenHandler(ITokenProvider tokenProvider)
    {
        _tokenProvider = tokenProvider;
    }

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = await _tokenProvider.GetTokenAsync().ConfigureAwait(false);
        if (!string.IsNullOrWhiteSpace(token))
        {
            request.Headers.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);
        }

        return await base.SendAsync(request, cancellationToken).ConfigureAwait(false);
    }
}

/// <summary>
/// Base for typed service clients. Serializes with camelCase JSON (matching the API),
/// maps 401 responses to <see cref="UnauthorizedApiException"/> and other errors to <see cref="ApiException"/>.
/// </summary>
public abstract class ApiClientBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        PropertyNameCaseInsensitive = true,
    };

    protected readonly HttpClient Http;

    protected ApiClientBase(HttpClient http)
    {
        Http = http;
    }

    protected string Url(string path) => $"{ApiConstants.ApiVersion}/{path.TrimStart('/')}";

    protected async Task<TResponse> GetAsync<TResponse>(string path)
    {
        using var response = await Http.GetAsync(Url(path), CancellationToken.None).ConfigureAwait(false);
        await ThrowIfErrorAsync(response).ConfigureAwait(false);
        return (await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, CancellationToken.None).ConfigureAwait(false))!;
    }

    protected async Task<TResponse> PostAsync<TBody, TResponse>(string path, TBody body)
    {
        using var response = await Http.PostAsJsonAsync(Url(path), body, JsonOptions).ConfigureAwait(false);
        await ThrowIfErrorAsync(response).ConfigureAwait(false);
        return (await response.Content.ReadFromJsonAsync<TResponse>(JsonOptions, CancellationToken.None).ConfigureAwait(false))!;
    }

    /// <summary>POST that returns no body (204).</summary>
    protected async Task PostAsync<TBody>(string path, TBody body)
    {
        using var response = await Http.PostAsJsonAsync(Url(path), body, JsonOptions).ConfigureAwait(false);
        await ThrowIfErrorAsync(response).ConfigureAwait(false);
    }

    /// <summary>PUT that returns 204 No Content.</summary>
    protected async Task PutAsync<TBody>(string path, TBody body)
    {
        using var response = await Http.PutAsJsonAsync(Url(path), body, JsonOptions).ConfigureAwait(false);
        await ThrowIfErrorAsync(response).ConfigureAwait(false);
    }

    /// <summary>DELETE that returns 204 No Content.</summary>
    protected async Task DeleteAsync(string path)
    {
        using var response = await Http.DeleteAsync(Url(path), CancellationToken.None).ConfigureAwait(false);
        await ThrowIfErrorAsync(response).ConfigureAwait(false);
    }

    private static async Task ThrowIfErrorAsync(HttpResponseMessage response)
    {
        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            var body = await response.Content.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);
            throw new UnauthorizedApiException(ApiException.FromErrorBody(401, body).Message);
        }

        if (!response.IsSuccessStatusCode)
        {
            var body = await response.Content.ReadAsStringAsync(CancellationToken.None).ConfigureAwait(false);
            throw ApiException.FromErrorBody((int)response.StatusCode, body);
        }
    }
}
