using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Infrastructure.Persistence;

namespace SusheelaAssessment.Infrastructure;

/// <summary>
/// Database initializer for seeding initial data
/// </summary>
public class DbInitializer
{
    public static async Task InitializeAsync(AppDbContext context)
    {
        // Ensure database is created
        await context.Database.EnsureCreatedAsync();

        // Check if already seeded
        if (context.Providers.Any())
            return;

        // Seed Providers
        var providers = new List<Provider>
        {
            new Provider
            {
                ProviderName = "Community Health Clinic",
                County = "King County",
                Status = "Active",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new Provider
            {
                ProviderName = "Primary Care Plus",
                County = "Pierce County",
                Status = "Active",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new Provider
            {
                ProviderName = "Westside Medical Center",
                County = "Snohomish County",
                Status = "Inactive",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new Provider
            {
                ProviderName = "Downtown Clinic",
                County = "King County",
                Status = "Pending",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new Provider
            {
                ProviderName = "Urgent Care Network",
                County = "Clark County",
                Status = "Active",
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            }
        };

        await context.Providers.AddRangeAsync(providers);
        await context.SaveChangesAsync();

        // Seed Licenses for each provider
        var licenses = new List<License>
        {
            // Community Health Clinic
            new License
            {
                ProviderId = providers[0].ProviderId,
                LicenseNumber = "LIC001-2024",
                LicenseStatus = "Active",
                ExpirationDate = DateTime.UtcNow.AddYears(2),
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new License
            {
                ProviderId = providers[0].ProviderId,
                LicenseNumber = "LIC002-2024",
                LicenseStatus = "Active",
                ExpirationDate = DateTime.UtcNow.AddMonths(-1), // Expired
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            // Primary Care Plus
            new License
            {
                ProviderId = providers[1].ProviderId,
                LicenseNumber = "LIC003-2024",
                LicenseStatus = "Active",
                ExpirationDate = DateTime.UtcNow.AddMonths(6),
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            new License
            {
                ProviderId = providers[1].ProviderId,
                LicenseNumber = "LIC004-2024",
                LicenseStatus = "Suspended",
                ExpirationDate = DateTime.UtcNow.AddYears(1),
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            // Westside Medical Center
            new License
            {
                ProviderId = providers[2].ProviderId,
                LicenseNumber = "LIC005-2024",
                LicenseStatus = "Expired",
                ExpirationDate = DateTime.UtcNow.AddMonths(-3),
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            // Downtown Clinic
            new License
            {
                ProviderId = providers[3].ProviderId,
                LicenseNumber = "LIC006-2024",
                LicenseStatus = "Active",
                ExpirationDate = DateTime.UtcNow.AddYears(3),
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            },
            // Urgent Care Network
            new License
            {
                ProviderId = providers[4].ProviderId,
                LicenseNumber = "LIC007-2024",
                LicenseStatus = "Active",
                ExpirationDate = DateTime.UtcNow.AddYears(1),
                CreatedDate = DateTime.UtcNow,
                IsDeleted = false
            }
        };

        await context.Licenses.AddRangeAsync(licenses);
        await context.SaveChangesAsync();
    }
}
