using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BeautyPlanner.Web.Auth;

/// <summary>
/// Shared codec that encodes a <see cref="ClaimsPrincipal"/>'s claims for a session round-trip, so the
/// authentication handler and the Blazor auth state provider always agree on the same identity.
/// </summary>
public static class PrincipalCodec
{
    /// <summary>Encodes the principal's claims as base64 JSON so they survive the session round-trip.</summary>
    public static string Serialize(ClaimsPrincipal principal)
    {
        var claims = principal.Identity is ClaimsIdentity identity
            ? identity.Claims
                .Select(claim => new ClaimEntry(claim.Type, claim.Value, claim.Issuer))
                .ToArray()
            : [];

        var json = JsonSerializer.Serialize(claims);
        return Convert.ToBase64String(Encoding.UTF8.GetBytes(json));
    }

    /// <summary>Decodes a principal produced by <see cref="Serialize"/>; returns null if the payload is malformed.</summary>
    public static ClaimsPrincipal? Deserialize(string serialized)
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
