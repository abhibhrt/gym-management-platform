using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

namespace Gym_Management.DTOs.Membership;

public class CreateMembershipDto
{
    [Required]
    public Guid GymId { get; set; }
    
    [Required]
    public MembershipPlan Plan { get; set; }
    
    [Required]
    public DateTime StartDate { get; set; }
    
    [Required]
    public string PaymentMethod { get; set; } = null!;
}