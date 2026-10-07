using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Gym_Management.Models;
using Gym_Management.Services;

namespace Gym_Management.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "SuperAdmin")]
public class VerifyController : ControllerBase
{
    private readonly VerifyService _verifyService;

    public VerifyController(VerifyService verifyService)
    {
        _verifyService = verifyService;
    }

    [HttpGet("pending-verification")]
    public async Task<IActionResult> PendingVerification()
    {
        return Ok(await _verifyService.GetPendingVerificationGymsAsync());
    }

    [HttpGet("pending-listing")]
    public async Task<IActionResult> PendingListing()
    {
        return Ok(await _verifyService.GetPendingListingGymsAsync());
    }

    [HttpGet("listed")]
    public async Task<IActionResult> ListedGyms()
    {
        return Ok(await _verifyService.GetListedGymsAsync());
    }

    [HttpPut("{gymId:guid}/verification")]
    public async Task<IActionResult> VerifyGym(
        Guid gymId,
        [FromQuery] GymVerificationStatus status)
    {
        var result = await _verifyService.UpdateVerificationStatusAsync(gymId, status);

        if (!result)
            return NotFound(new { message = "Gym not found." });

        return Ok(new
        {
            message = $"Verification status changed to {status}."
        });
    }

    [HttpPut("{gymId:guid}/listing")]
    public async Task<IActionResult> Listing(
        Guid gymId,
        [FromQuery] bool isListed)
    {
        try
        {
            var result = await _verifyService.UpdateListingStatusAsync(gymId, isListed);

            if (!result)
                return NotFound(new { message = "Gym not found." });

            return Ok(new
            {
                message = isListed
                    ? "Gym listed successfully."
                    : "Gym unlisted successfully."
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}