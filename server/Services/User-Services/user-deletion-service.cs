using Gym_Management.Data;

namespace Gym_Management.Services;

public class UserDeletionService
{
    private readonly ApplicationDbContext _context;

    public UserDeletionService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while deleting user '{id}'.", ex);
        }
    }
}