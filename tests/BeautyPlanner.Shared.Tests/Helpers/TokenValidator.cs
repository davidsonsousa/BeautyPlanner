namespace BeautyPlanner.Shared.Tests.Helpers;

/// <summary>
/// Validates a JWT using the specified <see cref="TokenValidationParameters"/>.
/// On validation failure the underlying <see cref="SecurityTokenException"/> is rethrown.
/// </summary>
public class TokenValidator
{
    private readonly TokenValidationParameters _parameters;

    public TokenValidator(TokenValidationParameters parameters)
    {
        ArgumentNullException.ThrowIfNull(parameters);
        _parameters = parameters;
    }

    public async Task<(ClaimsPrincipal Principal, TokenValidationResult Result)> ValidateTokenAsync(string token)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(token);

        var result = await new JsonWebTokenHandler().ValidateTokenAsync(token, _parameters);

        if (!result.IsValid)
        {
            throw result.Exception!;
        }

        return (new ClaimsPrincipal(result.ClaimsIdentity!), result);
    }
}
