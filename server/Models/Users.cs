namespace Gym_Management.Models;

public enum UserRole
{
    User,
    GymAdmin,
    SuperAdmin
}

public enum UserStatus
{
    Active,
    Blocked,
    Suspended
}

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = null!;
    public string Email { get; set; } = null!;
    public string? Mobile { get; set; }
    public string Password { get; set; } = null!;
    public ImageInfo? Image { get; set; }
    public Address? Address { get; set; }
    public UserRole Role { get; set; } = UserRole.User;
    public bool ProfileCompleted { get; set; } = false;
    public Gym? Gym { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();

}