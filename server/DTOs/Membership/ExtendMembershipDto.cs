using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

namespace Gym_Management.DTOs.Membership;

public class ExtendMembershipDto
{
    [Required]
    public Guid MembershipId { get; set; }
    
    [Required]
    public MembershipPlan ExtensionPlan { get; set; }
    
    [Required]
    [Range(0.01, double.MaxValue)]
    public decimal Amount { get; set; }
}