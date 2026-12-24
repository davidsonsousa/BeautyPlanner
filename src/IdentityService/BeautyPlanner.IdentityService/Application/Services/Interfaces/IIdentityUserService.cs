namespace BeautyPlanner.IdentityService.Application.Services.Interfaces;

public interface IIdentityUserService
{
    Task<IdentityResult> CreateAsync(ApplicationUser user, string password);

    Task<bool> CheckPasswordAsync(ApplicationUser user, string password);

    Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword);

    Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role);

    Task<IdentityResult> RemoveFromRoleAsync(ApplicationUser user, string role);

    Task<List<string>> GetRolesAsync(ApplicationUser user);

    Task<ApplicationUser?> FindByNameAsync(string username);

    Task<ApplicationUser?> FindByIdAsync(string id);

    Task<IdentityResult> DeleteAsync(ApplicationUser user);

    Task<IReadOnlyList<ApplicationUser>> ListAsync();
}
