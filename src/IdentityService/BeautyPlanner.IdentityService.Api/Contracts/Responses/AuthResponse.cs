namespace BeautyPlanner.IdentityService.Api.Contracts.Responses;

public record AuthResponse(
    string Username,
    string Email,
    Guid VanityId,
    List<string> Roles,
    string Token
);
