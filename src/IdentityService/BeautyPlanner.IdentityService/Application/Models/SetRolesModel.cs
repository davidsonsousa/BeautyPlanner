namespace BeautyPlanner.IdentityService.Application.Models;

public record SetRolesModel(
    Guid VanityId,
    List<string> Roles
);
