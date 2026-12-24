namespace BeautyPlanner.Shared.Tests.Builders;

public class JwtSettingsBuilder
{
    private string _issuer = "BeautyPlanner";
    private string _audience = "BeautyPlanner";
    private string _signingKey = "this-is-a-very-long-signing-key-for-testing-only-0123456789";
    private int _expiresMinutes = 60;

    public JwtSettingsBuilder WithIssuer(string? issuer)
    {
        _issuer = issuer ?? string.Empty;
        return this;
    }

    public JwtSettingsBuilder WithAudience(string? audience)
    {
        _audience = audience ?? string.Empty;
        return this;
    }

    public JwtSettingsBuilder WithSigningKey(string? signingKey)
    {
        _signingKey = signingKey ?? string.Empty;
        return this;
    }

    public JwtSettingsBuilder WithExpiresMinutes(int expiresMinutes)
    {
        _expiresMinutes = expiresMinutes;
        return this;
    }

    public JwtSettings Build()
    {
        return new JwtSettings
        {
            Issuer = _issuer,
            Audience = _audience,
            SigningKey = _signingKey,
            ExpiresMinutes = _expiresMinutes
        };
    }
}
