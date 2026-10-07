using Gym_Management.Data;
using Gym_Management.DTOs.Membership;
using Gym_Management.Models;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management.Services;

public class MembershipService
{
    private readonly ApplicationDbContext _context;

    public MembershipService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Membership> CreateMembershipAsync(Guid userId, CreateMembershipDto dto)
    {
        try
        {

            if (dto.StartDate.Date < DateTime.UtcNow.Date)
                throw new Exception("Start date cannot be in the past.");


            var existingMembership = await _context.Memberships.FirstOrDefaultAsync(m =>
                    m.UserId == userId &&
                    (m.Status == MembershipStatus.Pending ||
                     m.Status == MembershipStatus.Active));

            if (existingMembership != null)
                throw new Exception("You already have an active or pending membership.");

            var membership = new Membership
            {
                UserId = userId,
                GymId = dto.GymId,
                Plan = dto.Plan,
                StartDate = dto.StartDate,
                EndDate = CalculateEndDate(dto.StartDate, dto.Plan),
                Status = MembershipStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Memberships.Add(membership);
            await _context.SaveChangesAsync();

            return membership;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while creating the membership.", ex);
        }
    }

    public async Task<Membership> ExtendMembershipAsync(ExtendMembershipDto dto)
    {
        try
        {
            var membership = await _context.Memberships.FindAsync(dto.MembershipId);

            if (membership == null)
                throw new Exception("Membership not found.");

            var baseDate = membership.EndDate > DateTime.UtcNow
                ? membership.EndDate
                : DateTime.UtcNow;

            membership.Plan = dto.ExtensionPlan;
            membership.EndDate = CalculateEndDate(baseDate, dto.ExtensionPlan);
            membership.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            return membership;
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while extending the membership.", ex);
        }
    }

    public async Task<Membership?> GetByIdAsync(Guid id)
    {
        try
        {
            return await _context.Memberships.FindAsync(id);
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while retrieving the membership.", ex);
        }
    }

    public async Task<IEnumerable<Membership>> GetUserMembershipsAsync(Guid userId)
    {
        try
        {
            return await _context.Memberships
                .Where(m => m.UserId == userId)
                .OrderByDescending(m => m.CreatedAt)
                .ToListAsync();
        }
        catch (Exception ex)
        {
            throw new Exception("An error occurred while retrieving user memberships.", ex);
        }
    }

    private DateTime CalculateEndDate(DateTime start, MembershipPlan plan)
    {
        return plan switch
        {
            MembershipPlan.Monthly => start.AddMonths(1),
            MembershipPlan.Quarterly => start.AddMonths(3),
            MembershipPlan.HalfYearly => start.AddMonths(6),
            MembershipPlan.Yearly => start.AddYears(1),
            _ => throw new ArgumentOutOfRangeException(nameof(plan), "Invalid membership plan selected.")
        };
    }
}