using Gym_Management.Data;
using Gym_Management.Models;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management.Services;

public class PaymentService
{
    private readonly ApplicationDbContext _context;

    public PaymentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Payment> ProcessPaymentAsync(Guid membershipId, Guid userId, decimal amount, string method)
    {
        try
        {
            var payment = new Payment
            {
                MembershipId = membershipId,
                UserId = userId,
                Amount = amount,
                PaymentMethod = method,
                Status = PaymentStatus.Pending
            };

            _context.Payments.Add(payment);
            await _context.SaveChangesAsync();

            return payment;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while processing the payment.", ex);
        }
    }

    public async Task UpdatePaymentStatusAsync(Guid paymentId, PaymentStatus status)
    {
        try
        {
            var payment = await _context.Payments.FindAsync(paymentId);

            if (payment == null)
                throw new Exception("Payment record not found.");

            payment.Status = status;

            if (status == PaymentStatus.Paid)
            {
                var membership = await _context.Memberships.FindAsync(payment.MembershipId);

                if (membership != null)
                {
                    membership.Status = MembershipStatus.Active;
                    membership.UpdatedAt = DateTime.UtcNow;
                }
            }

            await _context.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while updating the payment status.", ex);
        }
    }

    public decimal CalculateAmount(decimal monthly, MembershipPlan plan)
    {
        if (monthly <= 0)
            throw new Exception("Invalid monthly fee.");

        return plan switch
        {
            MembershipPlan.Monthly => monthly,
            MembershipPlan.Quarterly => monthly * 3,
            MembershipPlan.HalfYearly => monthly * 6,
            MembershipPlan.Yearly => monthly * 12,
            _ => throw new ArgumentOutOfRangeException(nameof(plan), "Invalid membership plan selected")
        };
    }

    public async Task<IEnumerable<Payment>> GetMembershipPaymentsAsync(Guid membershipId)
    {
        try
        {
            return await _context.Payments
                .Where(p => p.MembershipId == membershipId)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while retrieving membership payments.", ex);
        }
    }
}