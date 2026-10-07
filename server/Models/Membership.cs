using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

namespace Gym_Management.Models;

public enum MembershipPlan
{
    Monthly,
    Quarterly,
    HalfYearly,
    Yearly
}

public enum MembershipStatus
{
    Pending,
    Active,
    Expired,
    Cancelled
}


public class Membership
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public User User { get; set; } = null!;
    public Guid GymId { get; set; }
    public Gym Gym { get; set; } = null!;
    public MembershipPlan Plan { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public MembershipStatus Status { get; set; } = MembershipStatus.Pending;
    public ICollection<Payment>? Payments { get; set; } = new List<Payment>();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}