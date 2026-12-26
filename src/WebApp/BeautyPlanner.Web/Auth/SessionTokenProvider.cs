using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace BeautyPlanner.Web.Auth;

/// <summary>Session keys used to persist the authenticated user across requests.</summary>
public static class SessionKeys
{
    public const string Principal = "BeautyPlanner.Auth.Principal";
    public const string Token = "BeautyPlanner.Auth.Token";
}

/// <summary>Abstraction over where the current bearer token is kept.</summary>
public interface ITokenProvider
{
    Task<string?> GetTokenAsync();

    Task SetTokenAsync(string? token);
}

/// <summary>Stores the bearer token in the user's session so the API clients can attach it.</summary>
public class SessionTokenProvider : ITokenProvider
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    private ISession? Session => _httpContextAccessor.HttpContext?.Features.Get<ISessionFeature>()?.Session;

    public SessionTokenProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public Task<string?> GetTokenAsync() =>
        Task.FromResult(Session?.GetString(SessionKeys.Token));

    public Task SetTokenAsync(string? token)
    {
        if (Session is not null)
        {
            Session.SetString(SessionKeys.Token, token ?? string.Empty);
        }

        return Task.CompletedTask;
    }
}
