using Gym_Management.Models;
using Gym_Management.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly PaymentService _paymentService;

    public PaymentController(PaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpGet("{membershipId}")]
    public async Task<IActionResult> GetPayments(Guid membershipId)
    {
        return Ok(await _paymentService.GetMembershipPaymentsAsync(membershipId));
    }

    [HttpPut("{paymentId}/status")]
    public async Task<IActionResult> UpdateStatus(Guid paymentId, [FromBody] PaymentStatus status)
    {
        await _paymentService.UpdatePaymentStatusAsync(paymentId, status);

        return NoContent();
    }
}