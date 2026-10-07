using Microsoft.EntityFrameworkCore;
using Gym_Management.Models;

namespace Gym_Management.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Gym> Gyms { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    public DbSet<Payment> Payments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Mobile)
            .IsUnique();

        modelBuilder.Entity<User>()
            .OwnsOne(u => u.Address);

        modelBuilder.Entity<User>()
            .OwnsOne(u => u.Image);

        modelBuilder.Entity<Gym>()
            .OwnsOne(g => g.Address);

        modelBuilder.Entity<Gym>()
            .OwnsMany(g => g.Images);

        modelBuilder.Entity<Gym>()
            .Property(g => g.VerificationStatus)
            .HasConversion<string>();

        modelBuilder.Entity<Gym>()
            .Property(g => g.Facilities)
            .HasConversion(
                v => string.Join(',', v),
                v => v.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries
                ).ToList()
            );

        modelBuilder.Entity<Gym>()
            .HasOne(g => g.Admin)
            .WithOne(u => u.Gym)
            .HasForeignKey<Gym>(g => g.AdminId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}