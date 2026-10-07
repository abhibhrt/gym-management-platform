using System.Security.Claims;
using Gym_Management.DTOs.Membership;
using Gym_Management.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class MembershipController : ControllerBase
{
    private readonly MembershipService _membershipService;
    private readonly PaymentService _paymentService;
    private readonly GymService _gymService;

    public MembershipController(
        MembershipService membershipService,
        PaymentService paymentService,
        GymService gymService)
    {
        _membershipService = membershipService;
        _paymentService = paymentService;
        _gymService = gymService;
    }

    [HttpPost]
    public async Task<IActionResult> CreateMembership([FromBody] CreateMembershipDto dto)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var gym = await _gymService.GetGymByIdAsync(dto.GymId);

            if (gym == null)
                return NotFound(new { message = "Gym not found." });

            var membership = await _membershipService.CreateMembershipAsync(userId, dto);

            decimal amount = _paymentService.CalculateAmount(gym.MonthlyFee, dto.Plan);

            await _paymentService.ProcessPaymentAsync(
                membership.Id,
                userId,
                amount,
                dto.PaymentMethod);

            return Ok(membership);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPost("extend")]
    public async Task<IActionResult> ExtendMembership([FromBody] ExtendMembershipDto dto)
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var membership = await _membershipService.GetByIdAsync(dto.MembershipId);

            if (membership == null)
                return NotFound(new { message = "Membership not found." });

            if (membership.UserId != userId)
                return Forbid();

            var gym = await _gymService.GetGymByIdAsync(membership.GymId);

            if (gym == null)
                return NotFound(new { message = "Gym not found." });

            var updatedMembership = await _membershipService.ExtendMembershipAsync(dto);

            decimal amount = _paymentService.CalculateAmount(
                gym.MonthlyFee,
                dto.ExtensionPlan);

            await _paymentService.ProcessPaymentAsync(
                updatedMembership.Id,
                userId,
                amount,
                "Manual/Extension");

            return Ok(updatedMembership);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet]
    public async Task<IActionResult> GetMyMemberships()
    {
        try
        {
            var userId = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);

            var memberships = await _membershipService.GetUserMembershipsAsync(userId);

            return Ok(memberships);
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}