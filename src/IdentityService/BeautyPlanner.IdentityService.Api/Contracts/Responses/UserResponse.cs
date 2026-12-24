namespace BeautyPlanner.IdentityService.Api.Contracts.Responses;

public record UserResponse(
    Guid VanityId,
    string Username,
    string Email,
    List<string> Roles
);
