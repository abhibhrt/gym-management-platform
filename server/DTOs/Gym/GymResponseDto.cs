using Gym_Management.Models;

namespace Gym_Management.DTOs.Gym;

public class GymResponseDto
{
    public Guid Id { get; set; }

    public string Name { get; set; } = null!;

    public Address Address { get; set; } = null!;

    public decimal MonthlyFee { get; set; }

    public int Capacity { get; set; }

    public List<string> Facilities { get; set; } = new();

    public List<ImageInfo> Images { get; set; } = new();

    public Guid AdminId { get; set; }

    public GymVerificationStatus VerificationStatus { get; set; }

    public bool IsListed { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}