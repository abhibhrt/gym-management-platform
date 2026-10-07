using Gym_Management.Models;

namespace Gym_Management.DTOs.Membership;

public class MembershipDto
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public Guid GymId { get; set; }

    public MembershipPlan Plan { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime EndDate { get; set; }

    public MembershipStatus MembershipStatus { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}