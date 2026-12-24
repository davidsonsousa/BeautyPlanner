namespace BeautyPlanner.IdentityService.Application.Services.Interfaces;

public interface IIdentityRoleService
{
    Task<IdentityResult> CreateAsync(ApplicationRole role);

    Task<ApplicationRole?> FindByNameAsync(string roleName);

    Task<IdentityResult> DeleteAsync(ApplicationRole role);
}
