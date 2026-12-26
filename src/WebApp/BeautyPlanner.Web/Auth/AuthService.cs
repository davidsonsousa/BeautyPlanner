using BeautyPlanner.Web.Client;
using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Auth;

/// <summary>
/// Orchestrates the real auth flow: calls the Identity service, reconstructs the identity
/// from the issued JWT, and persists the principal + token in the session.
/// </summary>
public class AuthService
{
    private readonly IdentityClient _identity;
    private readonly SessionAuthStateProvider _authState;
    private readonly ITokenProvider _tokenProvider;

    public AuthService(IdentityClient identity, SessionAuthStateProvider authState, ITokenProvider tokenProvider)
    {
        _identity = identity;
        _authState = authState;
        _tokenProvider = tokenProvider;
    }

    public async Task<AuthResult> LoginAsync(string username, string password)
    {
        try
        {
            var response = await _identity.LoginAsync(new LoginRequest(username, password));
            await SignInAsync(response);
            return AuthResult.Success();
        }
        catch (UnauthorizedApiException ex)
        {
            return AuthResult.Failure(ex.Message);
        }
        catch (ApiException ex)
        {
            return AuthResult.Failure(ex.Message);
        }
    }

    public async Task<AuthResult> RegisterAsync(string username, string email, string password)
    {
        try
        {
            var response = await _identity.RegisterAsync(new RegisterRequest(username, email, password));
            await SignInAsync(response);
            return AuthResult.Success();
        }
        catch (ApiException ex)
        {
            return AuthResult.Failure(ex.Message);
        }
    }

    public async Task<AuthResult> ChangePasswordAsync(string currentPassword, string newPassword)
    {
        try
        {
            await _identity.ChangePasswordAsync(new ChangePasswordRequest(currentPassword, newPassword));
            return AuthResult.Success();
        }
        catch (ApiException ex)
        {
            return AuthResult.Failure(ex.Message);
        }
    }

    public async Task SignOutAsync()
    {
        await _tokenProvider.SetTokenAsync(null);
        await _authState.NotifyUserSignedOutAsync();
    }

    private async Task SignInAsync(AuthResponse response)
    {
        var principal = JwtTokenParser.Parse(response.Token);
        if (principal is null)
        {
            throw new InvalidOperationException("The token issued by the Identity service could not be parsed.");
        }

        await _tokenProvider.SetTokenAsync(response.Token);
        await _authState.NotifyUserSignedInAsync(principal);
    }
}
