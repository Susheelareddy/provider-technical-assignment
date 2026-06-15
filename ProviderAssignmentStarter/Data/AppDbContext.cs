using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Data
{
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

            // Configure Provider entity
            modelBuilder.Entity<Provider>(entity =>
            {
                entity.HasKey(e => e.ProviderId);
                
                entity.Property(e => e.ProviderName)
                    .IsRequired()
                    .HasMaxLength(200);
                
                entity.Property(e => e.County)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(e => e.Status)
                    .IsRequired()
                    .HasMaxLength(50);
                
                // Index on ProviderName for faster queries
                entity.HasIndex(e => e.ProviderName);
                
                // Soft delete query filter
                entity.HasQueryFilter(e => !e.IsDeleted);
                
                // Configure relationship
                entity.HasMany(e => e.Licenses)
                    .WithOne(l => l.Provider)
                    .HasForeignKey(l => l.ProviderId);
            });

            // Configure License entity
            modelBuilder.Entity<License>(entity =>
            {
                entity.HasKey(e => e.LicenseId);
                
                entity.Property(e => e.LicenseNumber)
                    .IsRequired()
                    .HasMaxLength(100);
                
                entity.Property(e => e.LicenseStatus)
                    .IsRequired()
                    .HasMaxLength(50);
                
                // Soft delete query filter
                entity.HasQueryFilter(e => !e.IsDeleted);
                
                // Unique constraint: LicenseNumber per Provider
                entity.HasIndex(e => new { e.ProviderId, e.LicenseNumber })
                    .IsUnique();
            });
        }

        public override int SaveChanges()
        {
            HandleSoftDelete();
            return base.SaveChanges();
        }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            HandleSoftDelete();
            return await base.SaveChangesAsync(cancellationToken);
        }

        private void HandleSoftDelete()
        {
            var deletedEntries = ChangeTracker.Entries()
                .Where(e => e.State == EntityState.Deleted && 
                           (e.Entity is Provider || e.Entity is License));

            foreach (var entry in deletedEntries)
            {
                entry.State = EntityState.Modified;
                
                if (entry.Entity is Provider provider)
                {
                    provider.IsDeleted = true;
                    provider.DeletedDate = DateTime.UtcNow;
                }
                else if (entry.Entity is License license)
                {
                    license.IsDeleted = true;
                    license.DeletedDate = DateTime.UtcNow;
                }
            }
        }
    }
}
