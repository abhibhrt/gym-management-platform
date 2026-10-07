using Gym_Management.Models;

namespace Gym_Management.DTOs.User;

public class UserDto
{
    public Guid Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string Mobile { get; set; } = null!;

    public ImageInfo? Image { get; set; }

    public Address? Address { get; set; }

    public UserRole Role { get; set; }

    public bool ProfileCompleted { get; set; }

    public UserStatus Status { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

}