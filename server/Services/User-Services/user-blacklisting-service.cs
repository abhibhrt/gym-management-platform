using Gym_Management.Data;
using Gym_Management.Models;

namespace Gym_Management.Services;

public class UserBlacklistingService
{
    private readonly ApplicationDbContext _context;

    public UserBlacklistingService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> BlacklistUserAsync(Guid id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            user.Status = UserStatus.Blocked;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception(
                $"An error occurred while blacklisting user '{id}'.",
                ex);
        }
    }
}