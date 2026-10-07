using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

namespace Gym_Management.DTOs.Gym;

public class GymCreateDto
{
    [Required(ErrorMessage = "Gym name is required.")]
    [StringLength(100, ErrorMessage = "Gym name cannot exceed 100 characters.")]
    public string Name { get; set; } = null!;

    [Required(ErrorMessage = "Address is required.")]
    public Address Address { get; set; } = null!;

    [Required(ErrorMessage = "Monthly fee is required.")]
    [Range(0, double.MaxValue, ErrorMessage = "Monthly fee must be greater than or equal to 0.")]
    public decimal MonthlyFee { get; set; }

    [Required(ErrorMessage = "Capacity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
    public int Capacity { get; set; }

    public List<string> Facilities { get; set; } = new();
}