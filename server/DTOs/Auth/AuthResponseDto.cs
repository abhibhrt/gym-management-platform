namespace Gym_Management.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = null!;

    public DateTime ExpiresAt { get; set; }
}