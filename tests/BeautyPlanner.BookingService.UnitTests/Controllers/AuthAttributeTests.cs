using System.Reflection;
using BeautyPlanner.BookingService.Api.Controllers;
using BeautyPlanner.Shared.Constants;
using Microsoft.AspNetCore.Authorization;

namespace BeautyPlanner.BookingService.UnitTests.Controllers;

public class AuthAttributeTests
{
    public static IEnumerable<object[]> ExpectedPolicies()
    {
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.CreateAppointment), Policies.Authenticated };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.UpdateAppointment), Policies.AdminOrStaff };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.ConfirmAppointment), Policies.AdminOrStaff };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.CancelAppointmentByClient), Policies.Authenticated };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.CancelAppointmentByStaff), Policies.AdminOrStaff };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.CompleteAppointment), Policies.AdminOrStaff };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.GetAppointment), Policies.Authenticated };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.GetAppointments), Policies.AdminOrStaff };
        yield return new object[] { typeof(AppointmentController), nameof(AppointmentController.GetAppointmentsByClient), Policies.Authenticated };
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
