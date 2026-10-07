using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

public enum PaymentStatus
{
    Pending,
    Paid,
    Failed,
    Refunded
}

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MembershipId { get; set; }
    public Membership Membership { get; set; } = null!;
    public Guid UserId { get; set; }
    public Guid GymId { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
    
    [MaxLength(50)]
    public string? PaymentMethod { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
}