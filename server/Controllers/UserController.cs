using Microsoft.AspNetCore.Mvc;
using Gym_Management.DTOs.User;
using Gym_Management.Services;
using Microsoft.AspNetCore.Authorization;
using Gym_Management.Extensions;

namespace Gym_Management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly UserReadService _userReadService;
    private readonly UserCreationService _userCreationService;
    private readonly UserUpdateService _userUpdateService;
    private readonly UserDeletionService _userDeletionService;

    private readonly UserBlacklistingService _userBlacklistingService;
    private readonly UserSuspensionService _userSuspensionService;
    private readonly UserActivationService _userActivationService;

    public UserController(
        UserReadService userReadService,
        UserCreationService userCreationService,
        UserUpdateService userUpdateService,
        UserDeletionService userDeletionService,
        UserBlacklistingService userBlacklistingService,
        UserSuspensionService userSuspensionService,
        UserActivationService userActivationService)
    {
        _userReadService = userReadService;
        _userCreationService = userCreationService;
        _userUpdateService = userUpdateService;
        _userDeletionService = userDeletionService;

        _userBlacklistingService = userBlacklistingService;
        _userSuspensionService = userSuspensionService;
        _userActivationService = userActivationService;
    }


    // ---------------------------  GET ALL USERS  ---------------------------
    [Authorize(Roles = "SuperAdmin")]
    [HttpGet("get-all-users")]
    public async Task<IActionResult> GetAllUsers(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        var pagedResult = await _userReadService.GetPagedUsersAsync(pageNumber, pageSize);

        return Ok(pagedResult);
    }

    // ---------------------------  GET SELECTED USER  ---------------------------


    [Authorize]
    [HttpGet("get-selected-user/{id:guid}")]
    public async Task<IActionResult> GetUser(Guid id)
    {
        var user = await _userReadService.GetUserByIdAsync(id);

        if (user == null)
            return NotFound(new
            {
                message = "User not found."
            });

        return Ok(user);
    }

    [Authorize]
    [HttpGet("get-my-profile")]
    public async Task<IActionResult> GetMyProfile()
    {
        var userId = User.GetUserId();

        if (userId == Guid.Empty)
        {
            return Unauthorized(new { message = "Invalid token user identity." });
        }

        var user = await _userReadService.GetUserByIdAsync(userId);

        if (user == null)
        {
            return NotFound(new { message = "User profile not found." });
        }

        return Ok(user);
    }


    // ---------------------------  CREATE USER  ---------------------------


    [HttpPost("create-new-user")]
    public async Task<IActionResult> CreateUser(CreateUserDto dto)
    {
        var created = await _userCreationService.CreateUserAsync(dto);

        if (!created)
            return BadRequest(new
            {
                message = "Failed to create user."
            });

        return Ok(new
        {
            message = "User created successfully."
        });
    }



    // ---------------------------  UPDATE USER  ---------------------------


    [Authorize]
    [HttpPut("update-existing-user/{id:guid}")]
    public async Task<IActionResult> UpdateUser(
        Guid id,
        UpdateUserDto dto)
    {
        var updated = await _userUpdateService.UpdateUserAsync(id, dto);

        if (!updated)
            return NotFound(new
            {
                message = "User not found."
            });

        return Ok(new
        {
            message = "User updated successfully."
        });
    }



    // ---------------------------  DELETE USER  ---------------------------


    [Authorize]
    [HttpDelete("delete-existing-user/{id:guid}")]
    public async Task<IActionResult> DeleteUser(Guid id)
    {
        var deleted = await _userDeletionService.DeleteUserAsync(id);

        if (!deleted)
            return NotFound(new
            {
                message = "User not found."
            });

        return Ok(new
        {
            message = "User deleted successfully."
        });
    }



    // ---------------------------  BLACKLIST / BLOCK USER  ---------------------------


    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("blacklist-user/{id:guid}")]
    public async Task<IActionResult> BlacklistUser(Guid id)
    {
        var blocked =
            await _userBlacklistingService.BlacklistUserAsync(id);

        if (!blocked)
            return NotFound(new
            {
                message = "User not found."
            });

        return Ok(new
        {
            message = "User blacklisted successfully."
        });
    }



    // ---------------------------  SUSPEND USER  ---------------------------


    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("suspend-user/{id:guid}")]
    public async Task<IActionResult> SuspendUser(Guid id)
    {
        var suspended =
            await _userSuspensionService.SuspendUserAsync(id);

        if (!suspended)
            return NotFound(new
            {
                message = "User not found."
            });

        return Ok(new
        {
            message = "User suspended successfully."
        });
    }



    // ---------------------------  ACTIVATE USER  ---------------------------


    [Authorize(Roles = "SuperAdmin")]
    [HttpPut("activate-user/{id:guid}")]
    public async Task<IActionResult> ActivateUser(Guid id)
    {
        var activated =
            await _userActivationService.ActivateUserAsync(id);

        if (!activated)
            return NotFound(new
            {
                message = "User not found."
            });

        return Ok(new
        {
            message = "User activated successfully."
        });
    }
}