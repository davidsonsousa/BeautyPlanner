namespace BeautyPlanner.Shared.Infrastructure.Auth;

public class JwtSettings
{
    public const string ConfigurationSectionName = "Jwt";

    public string Issuer { get; set; } = string.Empty;

    public string Audience { get; set; } = string.Empty;

    public string SigningKey { get; set; } = string.Empty;

    public int ExpiresMinutes { get; set; } = 60;

    public void Validate()
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(Issuer, nameof(Issuer));
        ArgumentException.ThrowIfNullOrWhiteSpace(Audience, nameof(Audience));
        ArgumentException.ThrowIfNullOrWhiteSpace(SigningKey, nameof(SigningKey));

        if (ExpiresMinutes <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ExpiresMinutes), ExpiresMinutes, "Token lifetime must be greater than zero minutes.");
        }
    }
}
