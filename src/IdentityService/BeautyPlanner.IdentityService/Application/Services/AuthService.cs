namespace BeautyPlanner.IdentityService.Application.Services;

public class AuthService : IAuthService
{
    private readonly IIdentityUserService _identityUserService;
    private readonly IIdentityRoleService _identityRoleService;
    private readonly JwtTokenGenerator _tokenGenerator;

    public AuthService(
        IIdentityUserService identityUserService,
        IIdentityRoleService identityRoleService,
        JwtTokenGenerator tokenGenerator)
    {
        _identityUserService = identityUserService;
        _identityRoleService = identityRoleService;
        _tokenGenerator = tokenGenerator;
    }

    public async Task<Result<AuthResult>> RegisterAsync(RegisterModel model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Username);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Email);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Password);

        var role = await EnsureRoleExistsAsync(Roles.Client);
        if (role is null)
        {
            return Result<AuthResult>.Failure($"Failed to create the '{Roles.Client}' role.");
        }

        var user = new ApplicationUser
        {
            UserName = model.Username,
            Email = model.Email
        };
        user.Id = user.VanityId.ToString("D");

        var createResult = await _identityUserService.CreateAsync(user, model.Password);
        if (!createResult.Succeeded)
        {
            return Result<AuthResult>.Failure(createResult.FormatErrors());
        }

        var addToRoleResult = await _identityUserService.AddToRoleAsync(user, Roles.Client);
        if (!addToRoleResult.Succeeded)
        {
            return Result<AuthResult>.Failure(addToRoleResult.FormatErrors());
        }

        return Result<AuthResult>.Success(new AuthResult(
            model.Username,
            model.Email,
            user.VanityId,
            [Roles.Client],
            _tokenGenerator.GenerateToken(model.Username, [Roles.Client])
        ));
    }

    public async Task<Result<AuthResult>> LoginAsync(LoginModel model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Username);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Password);

        var user = await _identityUserService.FindByNameAsync(model.Username);
        if (user is null)
        {
            return Result<AuthResult>.Failure("Invalid username or password.");
        }

        var passwordValid = await _identityUserService.CheckPasswordAsync(user, model.Password);
        if (!passwordValid)
        {
            return Result<AuthResult>.Failure("Invalid username or password.");
        }

        var roles = await _identityUserService.GetRolesAsync(user);
        return Result<AuthResult>.Success(new AuthResult(
            user.UserName!,
            user.Email!,
            user.VanityId,
            roles,
            _tokenGenerator.GenerateToken(user.UserName!, roles)
        ));
    }

    public async Task<Result<UserResult>> GetCurrentUserAsync(string username)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);

        var user = await _identityUserService.FindByNameAsync(username) ?? throw new NotFoundException("User", username);
        var roles = await _identityUserService.GetRolesAsync(user);

        return Result<UserResult>.Success(new UserResult(user.VanityId, user.UserName!, user.Email!, roles));
    }

    public async Task<Result> ChangePasswordAsync(string username, ChangePasswordModel model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(username);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.CurrentPassword);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.NewPassword);

        var user = await _identityUserService.FindByNameAsync(username) ?? throw new NotFoundException("User", username);

        var result = await _identityUserService.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
        if (!result.Succeeded)
        {
            return Result.Failure(result.FormatErrors());
        }

        return Result.Success();
    }

    private async Task<ApplicationRole?> EnsureRoleExistsAsync(string roleName)
    {
        var role = await _identityRoleService.FindByNameAsync(roleName);
        if (role is not null)
        {
            return role;
        }

        var createResult = await _identityRoleService.CreateAsync(new ApplicationRole(roleName));
        if (!createResult.Succeeded)
        {
            return null;
        }

        return await _identityRoleService.FindByNameAsync(roleName);
    }
}
