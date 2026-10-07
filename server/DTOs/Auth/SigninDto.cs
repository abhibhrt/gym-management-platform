using System.ComponentModel.DataAnnotations;

namespace Gym_Management.DTOs.Auth;

public class SigninDto
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = null!;

    [Required]
    public string Password { get; set; } = null!;
}