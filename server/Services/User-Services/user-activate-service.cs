using Gym_Management.Data;
using Gym_Management.Models;

namespace Gym_Management.Services;

public class UserActivationService
{
    private readonly ApplicationDbContext _context;

    public UserActivationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> ActivateUserAsync(Guid id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            user.Status = UserStatus.Active;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"An error occurred while activating user '{id}'.",
                ex);
        }
    }
}