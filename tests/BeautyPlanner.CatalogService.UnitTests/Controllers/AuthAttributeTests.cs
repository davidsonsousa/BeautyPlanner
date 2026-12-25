using System.Reflection;
using BeautyPlanner.CatalogService.Api.Controllers;
using BeautyPlanner.Shared.Constants;
using Microsoft.AspNetCore.Authorization;

namespace BeautyPlanner.CatalogService.UnitTests.Controllers;

public class AuthAttributeTests
{
    public static IEnumerable<object[]> ExpectedPolicies()
    {
        yield return new object[] { typeof(TreatmentController), nameof(TreatmentController.CreateTreatment), Policies.AdminOrStaff };
        yield return new object[] { typeof(TreatmentController), nameof(TreatmentController.UpdateTreatment), Policies.AdminOrStaff };
        yield return new object[] { typeof(TreatmentController), nameof(TreatmentController.GetTreatment), Policies.Authenticated };
        yield return new object[] { typeof(TreatmentController), nameof(TreatmentController.GetTreatments), Policies.Authenticated };
        yield return new object[] { typeof(TreatmentController), nameof(TreatmentController.GetTreatmentLookup), Policies.Authenticated };
        yield return new object[] { typeof(TreatmentController), nameof(TreatmentController.DeleteTreatment), Policies.AdminOrStaff };
        yield return new object[] { typeof(TreatmentCategoryController), nameof(TreatmentCategoryController.CreateTreatmentCategory), Policies.AdminOnly };
        yield return new object[] { typeof(TreatmentCategoryController), nameof(TreatmentCategoryController.UpdateTreatmentCategory), Policies.AdminOnly };
        yield return new object[] { typeof(TreatmentCategoryController), nameof(TreatmentCategoryController.GetTreatmentCategory), Policies.Authenticated };
        yield return new object[] { typeof(TreatmentCategoryController), nameof(TreatmentCategoryController.GetTreatmentCategorys), Policies.Authenticated };
        yield return new object[] { typeof(TreatmentCategoryController), nameof(TreatmentCategoryController.DeleteTreatmentCategory), Policies.AdminOnly };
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
