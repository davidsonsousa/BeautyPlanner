namespace BeautyPlanner.IdentityService.Api.Contracts.Requests;

public record CreateUserRequest(
    string Username,
    string Email,
    string Password,
    string Role
);
