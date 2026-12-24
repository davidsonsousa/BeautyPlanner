namespace BeautyPlanner.IdentityService.Application.Services;

public static class IdentityResultExtensions
{
    public static string FormatErrors(this IdentityResult result)
    {
        if (result.Succeeded)
        {
            return "Unknown error.";
        }

        return string.Join(" ", result.Errors.Select(error => error.Description));
    }
}
