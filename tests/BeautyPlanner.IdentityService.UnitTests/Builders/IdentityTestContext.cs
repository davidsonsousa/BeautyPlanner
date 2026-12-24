using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using IdentityDbContext = BeautyPlanner.IdentityService.Infrastructure.Persistence.IdentityDbContext;

namespace BeautyPlanner.IdentityService.UnitTests.Builders;

public sealed class IdentityTestContext : IDisposable
{
    private readonly ServiceProvider _serviceProvider;
    private readonly IServiceScope _scope;

    public IdentityTestContext()
    {
        var services = new ServiceCollection();

        services.AddLogging();
        services.AddDbContext<IdentityDbContext>(options =>
            options.UseInMemoryDatabase($"identity-tests-{Guid.NewGuid()}"));

        services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
        {
            options.User.RequireUniqueEmail = true;
        })
        .AddEntityFrameworkStores<IdentityDbContext>();

        _serviceProvider = services.BuildServiceProvider();
        _scope = _serviceProvider.CreateScope();
    }

    public IdentityDbContext Context
        => _scope.ServiceProvider.GetRequiredService<IdentityDbContext>();

    public UserManager<ApplicationUser> CreateUserManager()
        => _scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

    public RoleManager<ApplicationRole> CreateRoleManager()
        => _scope.ServiceProvider.GetRequiredService<RoleManager<ApplicationRole>>();

    public void Dispose()
    {
        _scope.Dispose();
        _serviceProvider.Dispose();
    }
}
