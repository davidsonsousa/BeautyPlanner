namespace BeautyPlanner.IdentityService.Application.Models;

public record CreateUserModel(
    string Username,
    string Email,
    string Password,
    string Role
);
