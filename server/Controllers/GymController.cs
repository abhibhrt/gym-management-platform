using Microsoft.AspNetCore.Mvc;
using Gym_Management.DTOs.Gym;
using Gym_Management.Services;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;

namespace Gym_Management.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GymController : ControllerBase
{
    private readonly GymService _gymService;

    public GymController(GymService gymService)
    {
        _gymService = gymService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllGyms()
    {
        var gyms = await _gymService.GetAllGymsAsync();
        return Ok(gyms);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetGym(Guid id)
    {
        var gym = await _gymService.GetGymByIdAsync(id);

        if (gym == null)
            return NotFound();

        return Ok(gym);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateGym(GymCreateDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        await _gymService.CreateGymAsync(userId, dto);

        return Ok(new
        {
            message = "Gym created successfully."
        });
    }

    [Authorize]
    [HttpPut("{id:guid}")]
    public async Task<IActionResult> UpdateGym(Guid id, GymUpdateDto dto)
    {
        var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

        var updated = await _gymService.UpdateGymAsync(id, userId, dto);

        if (!updated)
            return Forbid();

        return Ok(new
        {
            message = "Gym updated successfully."
        });
    }

    [Authorize]
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteGym(Guid id)
    {
        var deleted = await _gymService.DeleteGymAsync(id);

        if (!deleted)
            return NotFound();

        return Ok(new
        {
            message = "Gym deleted successfully."
        });
    }
}