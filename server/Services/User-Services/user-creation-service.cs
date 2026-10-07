using Microsoft.EntityFrameworkCore;
using Gym_Management.Data;
using Gym_Management.DTOs.User;
using Gym_Management.Models;

namespace Gym_Management.Services;

public class UserCreationService
{
    private readonly ApplicationDbContext _context;

    public UserCreationService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<bool> CreateUserAsync(CreateUserDto dto)
    {
        try
        {
            bool emailExists = await _context.Users
                .AnyAsync(u => u.Email == dto.Email);

            if (emailExists)
                throw new InvalidOperationException("This email is already registered.");

            var user = new User
            {
                Name = dto.Name,
                Email = dto.Email,
                Password = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                Role = dto.Role,
                ProfileCompleted = false,
                Status = UserStatus.Active
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while creating the user.", ex);
        }
    }
}