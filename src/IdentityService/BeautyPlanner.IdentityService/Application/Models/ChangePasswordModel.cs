namespace BeautyPlanner.IdentityService.Application.Models;

public record ChangePasswordModel(
    string CurrentPassword,
    string NewPassword
);
