using Microsoft.EntityFrameworkCore;
using Gym_Management.Data;
using Gym_Management.DTOs.Gym;
using Gym_Management.Models;

namespace Gym_Management.Services;

public class VerifyService
{
    private readonly ApplicationDbContext _context;

    public VerifyService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<List<GymResponseDto>> GetPendingVerificationGymsAsync()
    {
        return await _context.Gyms
            .AsNoTracking()
            .Where(g => g.VerificationStatus == GymVerificationStatus.Pending)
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

    public async Task<List<GymResponseDto>> GetPendingListingGymsAsync()
    {
        return await _context.Gyms
            .AsNoTracking()
            .Where(g => g.VerificationStatus == GymVerificationStatus.Verified &&
                        !g.IsListed)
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

    public async Task<List<GymResponseDto>> GetListedGymsAsync()
    {
        return await _context.Gyms
            .AsNoTracking()
            .Where(g => g.IsListed)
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

    public async Task<bool> UpdateVerificationStatusAsync(Guid gymId, GymVerificationStatus status)
    {
        var gym = await _context.Gyms.FindAsync(gymId);

        if (gym == null)
            return false;

        gym.VerificationStatus = status;

        if (status == GymVerificationStatus.Rejected)
            gym.IsListed = false;

        gym.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> UpdateListingStatusAsync(Guid gymId, bool isListed)
    {
        var gym = await _context.Gyms.FindAsync(gymId);

        if (gym == null)
            return false;

        if (isListed && gym.VerificationStatus != GymVerificationStatus.Verified)
            throw new InvalidOperationException("Gym must be verified before listing.");

        gym.IsListed = isListed;
        gym.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}