using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

namespace Gym_Management.DTOs.Gym;

public class GymUpdateDto
{
    [StringLength(100, ErrorMessage = "Gym name cannot exceed 100 characters.")]
    public string? Name { get; set; }

    public Address? Address { get; set; }

    [Range(0, double.MaxValue, ErrorMessage = "Monthly fee must be greater than or equal to 0.")]
    public decimal? MonthlyFee { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Capacity must be greater than 0.")]
    public int? Capacity { get; set; }

    public List<string>? Facilities { get; set; }

    public List<ImageInfo>? Images { get; set; }
}