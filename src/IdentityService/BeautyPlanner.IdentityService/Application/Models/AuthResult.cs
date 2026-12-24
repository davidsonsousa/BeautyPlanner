namespace BeautyPlanner.IdentityService.Application.Models;

public record AuthResult(
    string Username,
    string Email,
    Guid VanityId,
    List<string> Roles,
    string Token
);
