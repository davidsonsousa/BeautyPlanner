namespace BeautyPlanner.IdentityService.Api.Extensions;

public static class UserMappingExtension
{
    public static CreateUserModel ToModel(this CreateUserRequest request)
    {
        return new CreateUserModel(request.Username, request.Email, request.Password, request.Role);
    }

    public static UserResponse ToResponse(this UserResult? result)
    {
        return new UserResponse(result!.VanityId, result.Username, result.Email, result.Roles);
    }

    public static List<UserResponse> ToResponse(this List<UserResult>? result)
    {
        return result!.Select(ToResponse).ToList();
    }
}
