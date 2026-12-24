namespace BeautyPlanner.IdentityService.Application.Services;

public class UserManagementService : IUserManagementService
{
    private static readonly string[] KnownRoles = [Roles.Admin, Roles.Staff, Roles.Client];

    private readonly IIdentityUserService _identityUserService;
    private readonly IIdentityRoleService _identityRoleService;

    public UserManagementService(
        IIdentityUserService identityUserService,
        IIdentityRoleService identityRoleService)
    {
        _identityUserService = identityUserService;
        _identityRoleService = identityRoleService;
    }

    public async Task<Result<UserResult>> CreateUserAsync(CreateUserModel model)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Username);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Email);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Password);
        ArgumentException.ThrowIfNullOrWhiteSpace(model.Role);

        if (!KnownRoles.Contains(model.Role))
        {
            return Result<UserResult>.Failure($"Unknown role '{model.Role}'.");
        }

        if (await _identityRoleService.FindByNameAsync(model.Role) is null)
        {
            return Result<UserResult>.Failure($"Role '{model.Role}' does not exist.");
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
            return Result<UserResult>.Failure(createResult.FormatErrors());
        }

        var addToRoleResult = await _identityUserService.AddToRoleAsync(user, model.Role);
        if (!addToRoleResult.Succeeded)
        {
            return Result<UserResult>.Failure(addToRoleResult.FormatErrors());
        }

        return Result<UserResult>.Success(new UserResult(user.VanityId, user.UserName, user.Email, [model.Role]));
    }

    public async Task<Result<List<UserResult>>> ListUsersAsync()
    {
        var users = await _identityUserService.ListAsync();
        var results = new List<UserResult>(users.Count);

        foreach (var user in users)
        {
            var roles = await _identityUserService.GetRolesAsync(user);
            results.Add(MapToUserResult(user, roles));
        }

        return Result<List<UserResult>>.Success(results);
    }

    public async Task<Result<UserResult>> GetUserAsync(Guid vanityId)
    {
        var user = await _identityUserService.FindByIdAsync(vanityId.ToString("D")) ?? throw new NotFoundException("User", vanityId);
        var roles = await _identityUserService.GetRolesAsync(user);

        return Result<UserResult>.Success(MapToUserResult(user, roles));
    }

    public async Task<Result> SetRolesAsync(Guid vanityId, List<string> roles)
    {
        ArgumentNullException.ThrowIfNull(roles);

        if (roles.Count == 0)
        {
            return Result.Failure("At least one role is required.");
        }

        foreach (var role in roles)
        {
            if (!KnownRoles.Contains(role))
            {
                return Result.Failure($"Unknown role '{role}'.");
            }
        }

        var user = await _identityUserService.FindByIdAsync(vanityId.ToString("D")) ?? throw new NotFoundException("User", vanityId);
        var currentRoles = await _identityUserService.GetRolesAsync(user);

        foreach (var roleToRemove in currentRoles.Where(role => !roles.Contains(role)))
        {
            var removeResult = await _identityUserService.RemoveFromRoleAsync(user, roleToRemove);
            if (!removeResult.Succeeded)
            {
                return Result.Failure(removeResult.FormatErrors());
            }
        }

        foreach (var roleToAdd in roles.Where(role => !currentRoles.Contains(role)))
        {
            var addResult = await _identityUserService.AddToRoleAsync(user, roleToAdd);
            if (!addResult.Succeeded)
            {
                return Result.Failure(addResult.FormatErrors());
            }
        }

        return Result.Success();
    }

    public async Task DeleteUserAsync(Guid vanityId)
    {
        var user = await _identityUserService.FindByIdAsync(vanityId.ToString("D")) ?? throw new NotFoundException("User", vanityId);

        var deleteResult = await _identityUserService.DeleteAsync(user);
        if (!deleteResult.Succeeded)
        {
            throw new ConflictException($"Could not delete user '{user.UserName}'. {deleteResult.FormatErrors()}");
        }
    }

    private static UserResult MapToUserResult(ApplicationUser user, List<string> roles)
        => new(user.VanityId, user.UserName!, user.Email!, roles);
}
