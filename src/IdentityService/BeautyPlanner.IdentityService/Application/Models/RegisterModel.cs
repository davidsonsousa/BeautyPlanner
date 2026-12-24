namespace BeautyPlanner.IdentityService.Application.Models;

public record RegisterModel(
    string Username,
    string Email,
    string Password
);
