using BeautyPlanner.Web.Models;

namespace BeautyPlanner.Web.Client;

/// <summary>Typed client for the Identity service (auth + user management).</summary>
public class IdentityClient : ApiClientBase
{
    public IdentityClient(HttpClient http) : base(http) { }

    public Task<AuthResponse> RegisterAsync(RegisterRequest request) =>
        PostAsync<RegisterRequest, AuthResponse>("auth/register", request);

    public Task<AuthResponse> LoginAsync(LoginRequest request) =>
        PostAsync<LoginRequest, AuthResponse>("auth/login", request);

    public Task<UserResponse> GetMeAsync() =>
        GetAsync<UserResponse>("auth/me");

    public Task ChangePasswordAsync(ChangePasswordRequest request) =>
        PostAsync("auth/password", request);

    // User management (AdminOnly)
    public Task<List<UserResponse>> ListUsersAsync() =>
        GetAsync<List<UserResponse>>("users");

    public Task<UserResponse> CreateUserAsync(CreateUserRequest request) =>
        PostAsync<CreateUserRequest, UserResponse>("users", request);

    public Task<UserResponse> GetUserAsync(Guid vanityId) =>
        GetAsync<UserResponse>($"users/{vanityId}");

    public Task SetUserRolesAsync(Guid vanityId, SetRolesRequest request) =>
        PutAsync($"users/{vanityId}/roles", request);

    public Task DeleteUserAsync(Guid vanityId) =>
        DeleteAsync($"users/{vanityId}");
}
