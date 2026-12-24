namespace BeautyPlanner.IdentityService.Api.Contracts.Requests;

public record RegisterRequest(
    string Username,
    string Email,
    string Password
);
