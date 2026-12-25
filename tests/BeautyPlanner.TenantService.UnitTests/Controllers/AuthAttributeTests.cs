using System.Reflection;
using BeautyPlanner.Shared.Constants;
using BeautyPlanner.TenantService.Api.Controllers;
using Microsoft.AspNetCore.Authorization;

namespace BeautyPlanner.TenantService.UnitTests.Controllers;

public class AuthAttributeTests
{
    public static IEnumerable<object[]> ExpectedPolicies()
    {
        yield return new object[] { typeof(TenantController), nameof(TenantController.CreateTenant), Policies.AdminOnly };
        yield return new object[] { typeof(TenantController), nameof(TenantController.UpdateTenant), Policies.AdminOnly };
        yield return new object[] { typeof(TenantController), nameof(TenantController.GetTenant), Policies.AdminOnly };
        yield return new object[] { typeof(TenantController), nameof(TenantController.GetTenants), Policies.AdminOnly };
        yield return new object[] { typeof(TenantController), nameof(TenantController.DeleteTenant), Policies.AdminOnly };
        yield return new object[] { typeof(SalonController), nameof(SalonController.CreateSalon), Policies.AdminOnly };
        yield return new object[] { typeof(SalonController), nameof(SalonController.UpdateSalon), Policies.AdminOnly };
        yield return new object[] { typeof(SalonController), nameof(SalonController.GetSalon), Policies.AdminOnly };
        yield return new object[] { typeof(SalonController), nameof(SalonController.GetSalons), Policies.AdminOnly };
        yield return new object[] { typeof(SalonController), nameof(SalonController.DeleteSalon), Policies.AdminOnly };
    }

    [Theory]
    [MemberData(nameof(ExpectedPolicies))]
    public void Action_Should_Require_Expected_Authorization_Policy(Type controllerType, string actionName, string expectedPolicy)
    {
        // Arrange
        var method = controllerType.GetMethod(actionName, BindingFlags.Public | BindingFlags.Instance);
        Assert.NotNull(method);

        // Act
        var policy = method!.GetCustomAttributes<AuthorizeAttribute>()
                           .Select(a => a.Policy)
                           .FirstOrDefault()
                     ?? method.DeclaringType!.GetCustomAttributes<AuthorizeAttribute>()
                              .Select(a => a.Policy)
                              .FirstOrDefault();

        // Assert
        Assert.Equal(expectedPolicy, policy);
    }
}
