namespace BeautyPlanner.IdentityService.Application.Services.Interfaces;

public interface IUserManagementService
{
    Task<Result<UserResult>> CreateUserAsync(CreateUserModel model);

    Task<Result<List<UserResult>>> ListUsersAsync();

    Task<Result<UserResult>> GetUserAsync(Guid vanityId);

    Task<Result> SetRolesAsync(Guid vanityId, List<string> roles);

    Task DeleteUserAsync(Guid vanityId);
}
