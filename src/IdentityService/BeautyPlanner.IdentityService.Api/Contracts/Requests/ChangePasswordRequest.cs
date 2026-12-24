namespace BeautyPlanner.IdentityService.Api.Contracts.Requests;

public record ChangePasswordRequest(
    string CurrentPassword,
    string NewPassword
);
