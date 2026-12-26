namespace BeautyPlanner.Web.Models;

// Identity service DTOs (camelCase on the wire; enums as numbers).

public record LoginRequest(string Username, string Password);

public record RegisterRequest(string Username, string Email, string Password);

public record ChangePasswordRequest(string CurrentPassword, string NewPassword);

public record CreateUserRequest(string Username, string Email, string Password, string Role);

public record SetRolesRequest(List<string> Roles);

public record AuthResponse(
    string Username,
    string Email,
    Guid VanityId,
    List<string> Roles,
    string Token
);

public record UserResponse(
    Guid VanityId,
    string Username,
    string Email,
    List<string> Roles
);
