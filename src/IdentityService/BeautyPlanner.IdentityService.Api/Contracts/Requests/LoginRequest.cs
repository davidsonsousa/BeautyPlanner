namespace BeautyPlanner.IdentityService.Api.Contracts.Requests;

public record LoginRequest(
    string Username,
    string Password
);
