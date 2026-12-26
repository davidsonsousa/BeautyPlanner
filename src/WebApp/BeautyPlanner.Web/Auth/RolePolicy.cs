using BeautyPlanner.Shared.Constants;

namespace BeautyPlanner.Web.Auth;

/// <summary>A single navigation entry and the minimum role required to see it.</summary>
public record NavItem(string Label, string Href, string? Policy);

/// <summary>
/// Central place for role-based navigation and route access.
/// Reuses the shared <see cref="Roles"/> and <see cref="Policies"/> constants so the web app
/// and the APIs never drift apart.
/// </summary>
public static class RolePolicy
{
    /// <summary>Nav items, in display order. <see cref="NavItem.Policy"/> is null for everyone authenticated.</summary>
    public static readonly NavItem[] NavItems =
    {
        new("Dashboard", "/dashboard", null),
        new("My Bookings", "/my-bookings", null),
        new("Bookings", "/bookings", Policies.AdminOrStaff),
        new("Clients", "/clients", Policies.AdminOrStaff),
        new("Staff", "/staff", Policies.AdminOrStaff),
        new("Professions", "/professions", Policies.AdminOrStaff),
        new("Availability", "/availability", Policies.AdminOrStaff),
        new("Catalog", "/catalog", null),
        new("Tenants", "/tenants", Policies.AdminOnly),
        new("Salons", "/salons", Policies.AdminOnly),
        new("Users", "/users", Policies.AdminOnly),
    };

    /// <summary>The policy each route requires, or null when any authenticated user may view it.</summary>
    public static string? RoutePolicy(string path) =>
        NavItems.FirstOrDefault(item => string.Equals(item.Href, path, StringComparison.OrdinalIgnoreCase))?.Policy;

    /// <summary>Nav items visible to a user with the given roles.</summary>
    public static IEnumerable<NavItem> NavItemsForRoles(IEnumerable<string> roles)
    {
        var roleSet = roles.Where(role => !string.IsNullOrEmpty(role)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return NavItems.Where(item =>
        {
            if (item.Policy is null)
            {
                return true;
            }

            if (item.Policy == Policies.AdminOrStaff)
            {
                return roleSet.Contains(Roles.Admin) || roleSet.Contains(Roles.Staff);
            }

            if (item.Policy == Policies.AdminOnly)
            {
                return roleSet.Contains(Roles.Admin);
            }

            return true;
        });
    }
}
