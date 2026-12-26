using BeautyPlanner.Web.Auth;
using BeautyPlanner.Web.Client;
using Microsoft.AspNetCore.Components;

namespace BeautyPlanner.Web.Components;

/// <summary>
/// Base for the role-gated pages: centralizes the 401 flow (expired or revoked session).
/// Any API call that returns 401 signs the user out and sends them back to /login.
/// </summary>
public abstract class AuthorizedPageBase : ComponentBase
{
    [Inject] protected AuthService AuthService { get; set; } = default!;

    [Inject] protected NavigationManager Navigation { get; set; } = default!;

    /// <summary>Runs a fire-and-forget API action; returns the exception (if any) instead of throwing.</summary>
    protected async Task<Exception?> RunAsync(Func<Task> action)
    {
        try
        {
            await action();
            return null;
        }
        catch (UnauthorizedApiException)
        {
            await SignOutAndRedirectAsync();
            return null;
        }
        catch (Exception ex)
        {
            return ex;
        }
    }

    /// <summary>Runs an API action that returns a value; returns the value or the exception (never throws).</summary>
    protected async Task<(T? Value, Exception? Error)> RunAsync<T>(Func<Task<T>> action)
    {
        try
        {
            return (await action(), null);
        }
        catch (UnauthorizedApiException)
        {
            await SignOutAndRedirectAsync();
            return (default, null);
        }
        catch (Exception ex)
        {
            return (default, ex);
        }
    }

    protected async Task SignOutAndRedirectAsync()
    {
        await AuthService.SignOutAsync();
        Navigation.NavigateTo("/login", forceLoad: true);
    }
}
