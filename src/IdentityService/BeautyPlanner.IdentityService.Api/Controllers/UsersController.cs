namespace BeautyPlanner.IdentityService.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Authorize(Policy = Policies.AdminOnly)]
[Route("v{version:apiVersion}/users")]
public class UsersController : BaseController
{
    private readonly IUserManagementService _userManagementService;

    public UsersController(IUserManagementService userManagementService, ILoggerFactory loggerFactory) : base(loggerFactory, nameof(UsersController))
    {
        _userManagementService = userManagementService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser(CreateUserRequest request)
    {
        LogInfo("CreateUser called with {Username}", request.Username);

        var result = await _userManagementService.CreateUserAsync(request.ToModel());

        if (!result.IsSuccess)
        {
            LogWarning("CreateUser failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        LogInfo("User created successfully {VanityId}", result.Value!.VanityId);

        return CreatedAtAction(nameof(GetUser), new { vanityId = result.Value.VanityId }, result.Value.ToResponse());
    }

    [HttpGet]
    public async Task<IActionResult> ListUsers()
    {
        LogInfo("ListUsers called");

        var result = await _userManagementService.ListUsersAsync();

        if (!result.IsSuccess)
        {
            LogWarning("ListUsers failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        LogInfo("Users retrieved successfully ({Count})", result.Value!.Count);

        return Ok(result.Value.ToResponse());
    }

    [HttpGet("{vanityId:guid}")]
    public async Task<IActionResult> GetUser(Guid vanityId)
    {
        LogInfo("GetUser called with {VanityId}", vanityId);

        var result = await _userManagementService.GetUserAsync(vanityId);

        if (!result.IsSuccess)
        {
            LogWarning("GetUser failed: {Error}", result.Error);
            return NotFound(new { error = result.Error });
        }

        LogInfo("User retrieved successfully {VanityId}", result.Value!.VanityId);

        return Ok(result.Value.ToResponse());
    }

    [HttpPut("{vanityId:guid}/roles")]
    public async Task<IActionResult> SetRoles(Guid vanityId, SetRolesRequest request)
    {
        LogInfo("SetRoles called with {VanityId}", vanityId);

        var result = await _userManagementService.SetRolesAsync(vanityId, request.Roles);

        if (!result.IsSuccess)
        {
            LogWarning("SetRoles failed: {Error}", result.Error);
            return BadRequest(new { error = result.Error });
        }

        LogInfo("Roles updated successfully {VanityId}", vanityId);

        return NoContent();
    }

    [HttpDelete("{vanityId:guid}")]
    public async Task<IActionResult> DeleteUser(Guid vanityId)
    {
        LogInfo("DeleteUser called with {VanityId}", vanityId);

        await _userManagementService.DeleteUserAsync(vanityId);

        LogInfo("User deleted successfully {VanityId}", vanityId);

        return NoContent();
    }
}
