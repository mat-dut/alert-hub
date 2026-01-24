using IncidentManagmentSystem.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace IncidentManagmentSystem.Server.Data;

public class ApplicationDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    // Dodaj DbSet dla Incident
    public DbSet<Incident> Incidents { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<User>(entity =>
        {
            entity.Property(e => e.FirstName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.LastName).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Department).HasMaxLength(100);
            entity.Property(e => e.Role).HasConversion<string>().HasMaxLength(50);
        });

        // (Opcjonalnie) jawna konfiguracja encji Incident
        builder.Entity<Incident>(entity =>
        {
            entity.Property(e => e.Title).HasMaxLength(200).IsRequired();
            entity.Property(e => e.Description).IsRequired();
            entity.Property(e => e.ReportedById).IsRequired();
            entity.Property(e => e.AssignedToId);
            entity.Property(e => e.CreatedAt);
            entity.Property(e => e.UpdatedAt);
            entity.Property(e => e.Status).IsRequired();
            entity.Property(e => e.Priority).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.Category).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.ImpactLevel).HasConversion<string>().HasMaxLength(50).IsRequired();
            entity.Property(e => e.ResolvedAt);
            entity.Property(e => e.ClosedAt);
            entity.Property(e => e.AffectedSystems).HasMaxLength(500);
        });
    }
}
