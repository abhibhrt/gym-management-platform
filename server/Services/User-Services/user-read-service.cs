using Microsoft.EntityFrameworkCore;
using Gym_Management.Data;
using Gym_Management.DTOs.User;
using Gym_Management.DTOs.Common;

namespace Gym_Management.Services;

public class UserReadService
{
    private readonly ApplicationDbContext _context;

    public UserReadService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<UserDto>> GetPagedUsersAsync(int pageNumber = 1, int pageSize = 10)
    {
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        try
        {
            var query = _context.Users.AsNoTracking();

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(u => u.CreatedAt)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Mobile = u.Mobile,
                    Image = u.Image,
                    Address = u.Address,
                    Role = u.Role,
                    Status = u.Status,
                    ProfileCompleted = u.ProfileCompleted,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToListAsync();

            return new PagedResult<UserDto>(items, totalCount, pageNumber, pageSize);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while retrieving paginated users.", ex);
        }
    }

    public async Task<UserDto?> GetUserByIdAsync(Guid id)
    {
        try
        {
            return await _context.Users
                .AsNoTracking()
                .Where(u => u.Id == id)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Name = u.Name,
                    Email = u.Email,
                    Mobile = u.Mobile,
                    Image = u.Image,
                    Address = u.Address,
                    Role = u.Role,
                    Status = u.Status,
                    ProfileCompleted = u.ProfileCompleted,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while retrieving user '{id}'.", ex);
        }
    }
}