namespace Gym_Management.Models;

public enum GymVerificationStatus
{
    Pending,
    Verified,
    Rejected
}

public class Gym
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = null!;

    public Address Address { get; set; } = null!;

    public decimal MonthlyFee { get; set; }

    public List<string> Facilities { get; set; } = new();

    public int Capacity { get; set; }

    public List<ImageInfo> Images { get; set; } = new();

    public Guid AdminId { get; set; }

    public User? Admin { get; set; }

    public GymVerificationStatus VerificationStatus { get; set; } = GymVerificationStatus.Pending;

    public bool IsListed { get; set; } = false;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Membership> Memberships { get; set; } = new List<Membership>();
}