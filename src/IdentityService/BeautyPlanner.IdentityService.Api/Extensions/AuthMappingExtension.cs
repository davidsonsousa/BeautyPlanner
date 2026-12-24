namespace BeautyPlanner.IdentityService.Api.Extensions;

public static class AuthMappingExtension
{
    public static RegisterModel ToModel(this RegisterRequest request)
    {
        return new RegisterModel(request.Username, request.Email, request.Password);
    }

    public static LoginModel ToModel(this LoginRequest request)
    {
        return new LoginModel(request.Username, request.Password);
    }

    public static ChangePasswordModel ToModel(this ChangePasswordRequest request)
    {
        return new ChangePasswordModel(request.CurrentPassword, request.NewPassword);
    }

    public static AuthResponse ToResponse(this AuthResult? result)
    {
        return new AuthResponse(result!.Username, result.Email, result.VanityId, result.Roles, result.Token);
    }
}
