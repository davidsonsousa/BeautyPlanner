namespace BeautyPlanner.IdentityService.Api.Contracts.Requests;

public record SetRolesRequest(
    List<string> Roles
);
