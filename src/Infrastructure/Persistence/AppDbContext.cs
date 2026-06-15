using Microsoft.EntityFrameworkCore;
using SusheelaAssessment.Domain.Entities;

namespace SusheelaAssessment.Infrastructure.Persistence;

/// <summary>
/// Application database context with soft delete support
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Provider> Providers { get; set; }
    public DbSet<License> Licenses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Provider configuration
        modelBuilder.Entity<Provider>(entity =>
        {
            entity.HasKey(e => e.ProviderId);
            entity.Property(e => e.ProviderName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.County).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.ProviderName);
            entity.HasIndex(e => e.IsDeleted);
        });

        // License configuration
        modelBuilder.Entity<License>(entity =>
        {
            entity.HasKey(e => e.LicenseId);
            entity.Property(e => e.LicenseNumber).IsRequired().HasMaxLength(100);
            entity.Property(e => e.LicenseStatus).IsRequired().HasMaxLength(50);
            entity.HasIndex(e => e.ProviderId);
            entity.HasIndex(e => e.IsDeleted);
            entity.HasOne(e => e.Provider)
                .WithMany(p => p.Licenses)
                .HasForeignKey(e => e.ProviderId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }

    /// <summary>
    /// Override SaveChanges to implement soft delete
    /// </summary>
    public override int SaveChanges()
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Deleted && entry.Entity is BaseEntity)
            {
                entry.State = EntityState.Modified;
                var baseEntity = (BaseEntity)entry.Entity;
                baseEntity.IsDeleted = true;
                baseEntity.DeletedDate = DateTime.UtcNow;
            }
        }
        return base.SaveChanges();
    }

    /// <summary>
    /// Override SaveChangesAsync to implement soft delete (async version)
    /// </summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        foreach (var entry in ChangeTracker.Entries())
        {
            if (entry.State == EntityState.Deleted && entry.Entity is BaseEntity)
            {
                entry.State = EntityState.Modified;
                var baseEntity = (BaseEntity)entry.Entity;
                baseEntity.IsDeleted = true;
                baseEntity.DeletedDate = DateTime.UtcNow;
            }
        }
        return await base.SaveChangesAsync(cancellationToken);
    }
}
