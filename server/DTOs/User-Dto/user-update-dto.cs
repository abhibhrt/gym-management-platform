using System.ComponentModel.DataAnnotations;
using Gym_Management.Models;

namespace Gym_Management.DTOs.User;

public class UpdateUserDto
{
    [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters.")]
    public string? Name { get; set; }

    [Phone(ErrorMessage = "Invalid mobile number.")]
    [StringLength(15, ErrorMessage = "Mobile number cannot exceed 15 characters.")]
    public string? Mobile { get; set; }

    [MinLength(8, ErrorMessage = "Password must be at least 8 characters.")]
    [MaxLength(100, ErrorMessage = "Password cannot exceed 100 characters.")]
    public string? Password { get; set; }

    public Address? Address { get; set; }
}