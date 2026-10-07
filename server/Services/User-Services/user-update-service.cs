using Gym_Management.Data;
using Gym_Management.DTOs.User;
using Gym_Management.Models;

namespace Gym_Management.Services;

public class UserUpdateService
{
    private readonly ApplicationDbContext _context;

    public UserUpdateService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> UpdateUserAsync(Guid id, UpdateUserDto dto)
    {
        try
        {
            var user = await _context.Users.FindAsync(id);

            if (user == null)
                return false;

            user.Name = dto.Name ?? user.Name;
            user.Mobile = dto.Mobile ?? user.Mobile;

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(dto.Password);
            }

            if (dto.Address != null)
            {
                user.Address ??= new Address();

                user.Address.State = dto.Address.State;
                user.Address.City = dto.Address.City;
                user.Address.Street = dto.Address.Street;
                user.Address.Pincode = dto.Address.Pincode;
            }

            user.ProfileCompleted = true;
            user.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while updating user '{id}'.", ex);
        }
    }
}