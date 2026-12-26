using System.Security.Claims;
using System.Text;
using System.Text.Json;

namespace BeautyPlanner.Web.Auth;

/// <summary>
/// Reads the (unsecured) payload of a JWT into a <see cref="ClaimsPrincipal"/>.
/// The Identity service already validated the signature; this only reconstructs the
/// identity from the claims the server wrote (<c>name</c>, <c>sub</c>, <c>jti</c>, <c>role[]</c>).
/// </summary>
public static class JwtTokenParser
{
    public static ClaimsPrincipal? Parse(string? token)
    {
        if (string.IsNullOrWhiteSpace(token))
        {
            return null;
        }

        var parts = token.Split('.');
        if (parts.Length != 3)
        {
            return null;
        }

        JsonElement root;
        try
        {
            using var document = JsonDocument.Parse(DecodeBase64Url(parts[1]));
            root = document.RootElement.Clone();
        }
        catch (JsonException)
        {
            return null;
        }

        if (root.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var username = ReadString(root, "name") ?? ReadString(root, "sub");
        if (string.IsNullOrWhiteSpace(username))
        {
            return null;
        }

        var identity = new ClaimsIdentity(AuthenticationMethod, ClaimTypes.Name, ClaimTypes.Role);
        identity.AddClaim(new Claim(ClaimTypes.Name, username));
        identity.AddClaim(new Claim("sub", username));

        if (ReadString(root, "jti") is { } jti)
        {
            identity.AddClaim(new Claim("jti", jti));
        }

        if (root.TryGetProperty("role", out var roles))
        {
            switch (roles.ValueKind)
            {
                case JsonValueKind.Array:
                    foreach (var element in roles.EnumerateArray())
                    {
                        if (element.ValueKind == JsonValueKind.String && element.GetString() is { Length: > 0 } role)
                        {
                            identity.AddClaim(new Claim(ClaimTypes.Role, role));
                        }
                    }
                    break;

                case JsonValueKind.String when roles.GetString() is { Length: > 0 } single:
                    identity.AddClaim(new Claim(ClaimTypes.Role, single));
                    break;
            }
        }

        return new ClaimsPrincipal(identity);
    }

    private static string? ReadString(JsonElement root, string name)
    {
        return root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetString()
            : null;
    }

    private static string DecodeBase64Url(string segment)
    {
        var padded = segment.Replace('-', '+').Replace('_', '/');
        switch (padded.Length % 4)
        {
            case 2:
                padded += "==";
                break;
            case 3:
                padded += "=";
                break;
        }

        return Encoding.UTF8.GetString(Convert.FromBase64String(padded));
    }

    private const string AuthenticationMethod = "BeautyPlanner.Jwt";
}
