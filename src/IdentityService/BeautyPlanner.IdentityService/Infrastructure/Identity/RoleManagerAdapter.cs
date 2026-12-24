namespace BeautyPlanner.IdentityService.Infrastructure.Identity;

public class RoleManagerAdapter : IIdentityRoleService
{
    private readonly RoleManager<ApplicationRole> _roleManager;

    public RoleManagerAdapter(RoleManager<ApplicationRole> roleManager)
    {
        _roleManager = roleManager;
    }

    public Task<IdentityResult> CreateAsync(ApplicationRole role)
    {
        return _roleManager.CreateAsync(role);
    }

    public Task<ApplicationRole?> FindByNameAsync(string roleName)
    {
        return _roleManager.FindByNameAsync(roleName);
    }

    public Task<IdentityResult> DeleteAsync(ApplicationRole role)
    {
        return _roleManager.DeleteAsync(role);
    }
}
