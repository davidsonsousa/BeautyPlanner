using System.Security.Claims;
using System.Text;
using System.Text.Json;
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
            : Deserialize(serialized) ?? Anonymous;

        return Task.FromResult(new AuthenticationState(principal));
    }

    public Task NotifyUserSignedInAsync(ClaimsPrincipal principal)
    {
        if (Session is not null)
        {
            Session.SetString(SessionKeys.Principal, Serialize(principal));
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

    /// <summary>Encodes the principal's claims as base64 JSON so they survive the session round-trip.</summary>
    private static string Serialize(ClaimsPrincipal principal)
    {
        var claims = principal.Identity is ClaimsIdentity identity
            ? identity.Claims
                .Select(claim => new ClaimEntry(claim.Type, claim.Value, claim.Issuer))
                .ToArray()
            : [];

        var json = JsonSerializer.Serialize(claims);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    private static ClaimsPrincipal? Deserialize(string serialized)
    {
        try
        {
            var json = Encoding.UTF8.GetString(Convert.FromBase64String(serialized));
            var entries = JsonSerializer.Deserialize<List<ClaimEntry>>(json) ?? [];

            var identity = new ClaimsIdentity(
                entries
                    .Where(entry => !string.IsNullOrWhiteSpace(entry.Name))
                    .Select(entry => new Claim(entry.Name, entry.Value, ClaimValueTypes.String, entry.Issuer)),
                "session");

            return new ClaimsPrincipal(identity);
        }
        catch (FormatException)
        {
            return null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private sealed record ClaimEntry(string Name, string Value, string? Issuer);
}
