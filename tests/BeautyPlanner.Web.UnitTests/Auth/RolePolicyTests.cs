using BeautyPlanner.Shared.Constants;
using BeautyPlanner.Web.Auth;

namespace BeautyPlanner.Web.UnitTests.Auth;

public class RolePolicyTests
{
    [Fact]
    public void NavItems_Should_Expose_Every_Route_Exactly_Once()
    {
        Assert.Equal(RolePolicy.NavItems.Length, RolePolicy.NavItems.Select(item => item.Href).Distinct().Count());
    }

    [Fact]
    public void Catalog_Should_Be_Open_To_Every_Authenticated_Role()
    {
        // Arrange
        var catalog = RolePolicy.NavItems.First(item => item.Href == "/catalog");

        // Act
        var routePolicy = RolePolicy.RoutePolicy("/catalog");

        // Assert
        Assert.Null(catalog.Policy);
        Assert.Null(routePolicy);
    }

    [Theory]
    [InlineData("/users", Policies.AdminOnly)]
    [InlineData("/salons", Policies.AdminOnly)]
    [InlineData("/tenants", Policies.AdminOnly)]
    [InlineData("/bookings", Policies.AdminOrStaff)]
    [InlineData("/clients", Policies.AdminOrStaff)]
    [InlineData("/staff", Policies.AdminOrStaff)]
    [InlineData("/professions", Policies.AdminOrStaff)]
    [InlineData("/availability", Policies.AdminOrStaff)]
    public void RoutePolicy_Should_Return_Expected_Policy(string path, string expectedPolicy)
    {
        Assert.Equal(expectedPolicy, RolePolicy.RoutePolicy(path));
    }

    [Theory]
    [InlineData("/dashboard")]
    [InlineData("/my-bookings")]
    public void RoutePolicy_Should_Be_Null_For_Anyone_Authenticated(string path)
    {
        Assert.Null(RolePolicy.RoutePolicy(path));
    }

    [Fact]
    public void RoutePolicy_Should_Be_Case_Insensitive_And_Null_For_Unknown_Route()
    {
        Assert.Equal(Policies.AdminOnly, RolePolicy.RoutePolicy("/USERS"));
        Assert.Null(RolePolicy.RoutePolicy("/unknown-route"));
    }

    [Fact]
    public void NavItemsForRoles_Should_Show_All_Items_To_Admin()
    {
        var items = RolePolicy.NavItemsForRoles(new[] { Roles.Admin }).ToList();

        Assert.Equal(RolePolicy.NavItems.Length, items.Count);
    }

    [Fact]
    public void NavItemsForRoles_Should_Hide_Admin_Only_Items_From_Staff()
    {
        // Arrange
        var items = RolePolicy.NavItemsForRoles(new[] { Roles.Staff }).ToList();

        // Act
        var hrefs = items.Select(item => item.Href).ToHashSet();

        // Assert
        Assert.Contains("/bookings", hrefs);
        Assert.Contains("/staff", hrefs);
        Assert.Contains("/availability", hrefs);
        Assert.Contains("/catalog", hrefs);
        Assert.DoesNotContain("/users", hrefs);
        Assert.DoesNotContain("/salons", hrefs);
        Assert.DoesNotContain("/tenants", hrefs);
    }

    [Fact]
    public void NavItemsForRoles_Should_Only_Show_Dashboard_MyBookings_And_Catalog_For_Client()
    {
        var items = RolePolicy.NavItemsForRoles(new[] { Roles.Client }).ToList();

        var expected = new[] { "/dashboard", "/my-bookings", "/catalog" };
        Assert.Equal(expected, items.Select(item => item.Href));
    }

    [Fact]
    public void NavItemsForRoles_Should_Fall_Back_To_Open_Items_Without_Roles()
    {
        var items = RolePolicy.NavItemsForRoles(Array.Empty<string>()).ToList();

        Assert.Equal(
            RolePolicy.NavItems.Where(item => item.Policy is null).Select(item => item.Href),
            items.Select(item => item.Href));
    }

    [Fact]
    public void NavItemsForRoles_Should_Be_Case_Insensitive_On_Roles()
    {
        var items = RolePolicy.NavItemsForRoles(new[] { "admin" }).ToList();

        Assert.Equal(RolePolicy.NavItems.Length, items.Count);
    }
}
