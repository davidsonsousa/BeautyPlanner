using System.Reflection;
using BeautyPlanner.ClientService.Api.Controllers;
using BeautyPlanner.Shared.Constants;
using Microsoft.AspNetCore.Authorization;

namespace BeautyPlanner.ClientService.UnitTests.Controllers;

public class AuthAttributeTests
{
    public static IEnumerable<object[]> ExpectedPolicies()
    {
        yield return new object[] { typeof(ClientController), nameof(ClientController.CreateClient), Policies.AdminOnly };
        yield return new object[] { typeof(ClientController), nameof(ClientController.UpdateClient), Policies.AdminOrStaff };
        yield return new object[] { typeof(ClientController), nameof(ClientController.GetClient), Policies.Authenticated };
        yield return new object[] { typeof(ClientController), nameof(ClientController.GetClients), Policies.AdminOrStaff };
        yield return new object[] { typeof(ClientController), nameof(ClientController.GetClientLookup), Policies.Authenticated };
        yield return new object[] { typeof(ClientController), nameof(ClientController.DeleteClient), Policies.AdminOnly };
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
