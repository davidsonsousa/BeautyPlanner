using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Features;

namespace BeautyPlanner.Web.Auth;

/// <summary>
/// Session-backed <see cref="AuthenticationStateProvider"/> (the documented Blazor Web App pattern).
/// The principal is persisted per session, so both static SSR and interactive server rendering
/// see the same authenticated user.
/// </summary>
public class SessionAuthStateProvider : AuthenticationStateProvider
{
    private static readonly ClaimsPrincipal Anonymous = new(new ClaimsIdentity());

    private readonly IHttpContextAccessor _httpContextAccessor;

    private ISession? Session => _httpContextAccessor.HttpContext?.Features.Get<ISessionFeature>()?.Session;

    public SessionAuthStateProvider(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    public override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var serialized = Session?.GetString(SessionKeys.Principal);
        var principal = string.IsNullOrEmpty(serialized)
            ? Anonymous
            : PrincipalCodec.Deserialize(serialized) ?? Anonymous;

        return Task.FromResult(new AuthenticationState(principal));
    }

    public Task NotifyUserSignedInAsync(ClaimsPrincipal principal)
    {
        if (Session is not null)
        {
            Session.SetString(SessionKeys.Principal, PrincipalCodec.Serialize(principal));
        }

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(principal)));
        return Task.CompletedTask;
    }

    public Task NotifyUserSignedOutAsync()
    {
        Session?.Remove(SessionKeys.Principal);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(Anonymous)));
        return Task.CompletedTask;
    }
}
