namespace BeautyPlanner.IdentityService.Infrastructure.Identity;

public class UserManagerAdapter : IIdentityUserService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public UserManagerAdapter(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public Task<IdentityResult> CreateAsync(ApplicationUser user, string password)
    {
        return _userManager.CreateAsync(user, password);
    }

    public Task<bool> CheckPasswordAsync(ApplicationUser user, string password)
    {
        return _userManager.CheckPasswordAsync(user, password);
    }

    public Task<IdentityResult> ChangePasswordAsync(ApplicationUser user, string currentPassword, string newPassword)
    {
        return _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
    }

    public Task<IdentityResult> AddToRoleAsync(ApplicationUser user, string role)
    {
        return _userManager.AddToRoleAsync(user, role);
    }

    public Task<IdentityResult> RemoveFromRoleAsync(ApplicationUser user, string role)
    {
        return _userManager.RemoveFromRoleAsync(user, role);
    }

    public async Task<List<string>> GetRolesAsync(ApplicationUser user)
    {
        return (await _userManager.GetRolesAsync(user)).ToList();
    }

    public Task<ApplicationUser?> FindByNameAsync(string username)
    {
        return _userManager.FindByNameAsync(username);
    }

    public Task<ApplicationUser?> FindByIdAsync(string id)
    {
        return _userManager.FindByIdAsync(id);
    }

    public Task<IdentityResult> DeleteAsync(ApplicationUser user)
    {
        return _userManager.DeleteAsync(user);
    }

    public async Task<IReadOnlyList<ApplicationUser>> ListAsync()
    {
        return await _userManager.Users.ToListAsync();
    }
}
