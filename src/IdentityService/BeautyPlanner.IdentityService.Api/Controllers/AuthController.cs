namespace BeautyPlanner.IdentityService.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("v{version:apiVersion}/auth")]
public class AuthController : BaseController
{
    private readonly IAuthService _authService;
    private readonly IUserContext _userContext;

    public AuthController(IAuthService authService, IUserContext userContext, ILoggerFactory loggerFactory) : base(loggerFactory, nameof(AuthController))
    {
        _authService = authService;
        _userContext = userContext;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        LogInfo("Register called with {Username}", request.Username);

        var result = await _authService.RegisterAsync(request.ToModel());

        if (!result.IsSuccess)
        {
            LogWarning("Register failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        LogInfo("User registered successfully {VanityId}", result.Value!.VanityId);

        return CreatedAtAction(nameof(GetCurrentUser), null, result.Value.ToResponse());
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        LogInfo("Login called with {Username}", request.Username);

        var result = await _authService.LoginAsync(request.ToModel());

        if (!result.IsSuccess)
        {
            LogWarning("Login failed: {Error}", result.Error);
            return Unauthorized(new { error = "Invalid username or password." });
        }

        LogInfo("User logged in successfully {VanityId}", result.Value!.VanityId);

        return Ok(result.Value.ToResponse());
    }

    [Authorize(Policy = Policies.Authenticated)]
    [HttpGet("me")]
    public async Task<IActionResult> GetCurrentUser()
    {
        var username = _userContext.GetCurrentUsername();
        LogInfo("GetCurrentUser called with {Username}", username);

        var result = await _authService.GetCurrentUserAsync(username);

        if (!result.IsSuccess)
        {
            LogWarning("GetCurrentUser failed: {Error}", result.Error);
            return NotFound(new { error = result.Error });
        }

        LogInfo("Current user retrieved successfully {VanityId}", result.Value!.VanityId);

        return Ok(result.Value.ToResponse());
    }

    [Authorize(Policy = Policies.Authenticated)]
    [HttpPost("password")]
    public async Task<IActionResult> ChangePassword(ChangePasswordRequest request)
    {
        var username = _userContext.GetCurrentUsername();
        LogInfo("ChangePassword called with {Username}", username);

        var result = await _authService.ChangePasswordAsync(username, request.ToModel());

        if (!result.IsSuccess)
        {
            LogWarning("ChangePassword failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        LogInfo("Password changed successfully {Username}", username);

        return NoContent();
    }
}
