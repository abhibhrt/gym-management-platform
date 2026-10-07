using Microsoft.EntityFrameworkCore;
using Gym_Management.Data;
using Gym_Management.DTOs.Gym;
using Gym_Management.Models;

namespace Gym_Management.Services;

public class GymService
{
    private readonly ApplicationDbContext _context;

    public GymService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<GymResponseDto>> GetAllGymsAsync()
    {
        try
        {
            return await _context.Gyms
                .AsNoTracking()
                .Where(g => g.IsListed && g.VerificationStatus == GymVerificationStatus.Verified)
                .Select(g => new GymResponseDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Address = g.Address,
                    MonthlyFee = g.MonthlyFee,
                    Capacity = g.Capacity,
                    Facilities = g.Facilities,
                    Images = g.Images,
                    AdminId = g.AdminId,
                    VerificationStatus = g.VerificationStatus,
                    IsListed = g.IsListed,
                    CreatedAt = g.CreatedAt,
                    UpdatedAt = g.UpdatedAt
                })
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while retrieving gyms.", ex);
        }
    }

    public async Task<GymResponseDto?> GetGymByIdAsync(Guid id)
    {
        try
        {
            return await _context.Gyms
                .AsNoTracking()
                .Where(g => g.Id == id)
                .Select(g => new GymResponseDto
                {
                    Id = g.Id,
                    Name = g.Name,
                    Address = g.Address,
                    MonthlyFee = g.MonthlyFee,
                    Capacity = g.Capacity,
                    Facilities = g.Facilities,
                    Images = g.Images,
                    AdminId = g.AdminId,
                    VerificationStatus = g.VerificationStatus,
                    IsListed = g.IsListed,
                    CreatedAt = g.CreatedAt,
                    UpdatedAt = g.UpdatedAt
                })
                .FirstOrDefaultAsync();
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while retrieving gym '{id}'.", ex);
        }
    }

    public async Task<bool> CreateGymAsync(Guid adminId, GymCreateDto dto)
    {
        try
        {
            var admin = await _context.Users.FindAsync(adminId);

            if (admin == null)
                throw new Exception("Admin not found.");

            var gym = new Gym
            {
                Name = dto.Name,
                Address = dto.Address,
                MonthlyFee = dto.MonthlyFee,
                Capacity = dto.Capacity,
                Facilities = dto.Facilities,
                AdminId = adminId,
                VerificationStatus = GymVerificationStatus.Pending,
                IsListed = false
            };

            _context.Gyms.Add(gym);

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while creating the gym.", ex);
        }
    }

    public async Task<bool> UpdateGymAsync(Guid gymId, Guid userId, GymUpdateDto dto)
    {
        try
        {
            var gym = await _context.Gyms.FirstOrDefaultAsync(g => g.Id == gymId && g.AdminId == userId);

            if (gym == null)
                return false;

            gym.Name = dto.Name ?? gym.Name;

            gym.MonthlyFee = dto.MonthlyFee ?? gym.MonthlyFee;
            gym.Capacity = dto.Capacity ?? gym.Capacity;

            if (dto.Address != null)
            {
                gym.Address.State = dto.Address.State;
                gym.Address.City = dto.Address.City;
                gym.Address.Street = dto.Address.Street;
                gym.Address.Pincode = dto.Address.Pincode;
            }

            if (dto.Facilities != null)
                gym.Facilities = dto.Facilities;

            if (dto.Images != null)
                gym.Images = dto.Images;

            gym.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while updating gym '{gymId}'.", ex);
        }
    }

    public async Task<bool> DeleteGymAsync(Guid id)
    {
        try
        {
            var gym = await _context.Gyms.FindAsync(id);

            if (gym == null)
                return false;

            _context.Gyms.Remove(gym);

            await _context.SaveChangesAsync();

            return true;
        }
        catch (Exception ex)
        {
            throw new Exception($"An error occurred while deleting gym '{id}'.", ex);
        }
    }
}