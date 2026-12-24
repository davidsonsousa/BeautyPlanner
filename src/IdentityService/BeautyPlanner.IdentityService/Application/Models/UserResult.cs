namespace BeautyPlanner.IdentityService.Application.Models;

public record UserResult(
    Guid VanityId,
    string Username,
    string Email,
    List<string> Roles
);
