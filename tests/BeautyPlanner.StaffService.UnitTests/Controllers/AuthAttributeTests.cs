using System.Reflection;
using BeautyPlanner.Shared.Constants;
using BeautyPlanner.StaffService.Api.Controllers;
using Microsoft.AspNetCore.Authorization;

namespace BeautyPlanner.StaffService.UnitTests.Controllers;

public class AuthAttributeTests
{
    public static IEnumerable<object[]> ExpectedPolicies()
    {
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.CreateStaffMember), Policies.AdminOrStaff };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.UpdateStaffMember), Policies.AdminOrStaff };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.GetStaffMember), Policies.AdminOrStaff };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.GetStaffMembers), Policies.Authenticated };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.GetStaffMemberLookup), Policies.Authenticated };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.DeleteStaffMember), Policies.AdminOrStaff };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.CreateAvailabilityPeriod), Policies.AdminOrStaff };
        yield return new object[] { typeof(StaffMemberController), nameof(StaffMemberController.GetAvailabilityPeriods), Policies.AdminOrStaff };
        yield return new object[] { typeof(ProfessionController), nameof(ProfessionController.CreateProfession), Policies.AdminOrStaff };
        yield return new object[] { typeof(ProfessionController), nameof(ProfessionController.UpdateProfession), Policies.AdminOrStaff };
        yield return new object[] { typeof(ProfessionController), nameof(ProfessionController.GetProfession), Policies.AdminOrStaff };
        yield return new object[] { typeof(ProfessionController), nameof(ProfessionController.GetProfessions), Policies.AdminOrStaff };
        yield return new object[] { typeof(ProfessionController), nameof(ProfessionController.DeleteProfession), Policies.AdminOrStaff };
        yield return new object[] { typeof(AvailabilityPeriodController), nameof(AvailabilityPeriodController.UpdateAvailabilityPeriod), Policies.AdminOrStaff };
        yield return new object[] { typeof(AvailabilityPeriodController), nameof(AvailabilityPeriodController.GetAvailabilityPeriod), Policies.AdminOrStaff };
        yield return new object[] { typeof(AvailabilityPeriodController), nameof(AvailabilityPeriodController.GetAvailabilityPeriods), Policies.AdminOrStaff };
        yield return new object[] { typeof(AvailabilityPeriodController), nameof(AvailabilityPeriodController.DeleteAvailabilityPeriod), Policies.AdminOrStaff };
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
