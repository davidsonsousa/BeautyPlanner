namespace BeautyPlanner.IdentityService.Application.Services.Interfaces;

public interface IAuthService
{
    Task<Result<AuthResult>> RegisterAsync(RegisterModel model);

    Task<Result<AuthResult>> LoginAsync(LoginModel model);

    Task<Result<UserResult>> GetCurrentUserAsync(string username);

    Task<Result> ChangePasswordAsync(string username, ChangePasswordModel model);
}
