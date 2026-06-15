using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Data.Repositories
{
    public class LicenseRepository : Repository<License>, ILicenseRepository
    {
        private readonly AppDbContext _context;

        public LicenseRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<License>> GetByProviderIdAsync(int providerId)
        {
            return await _context.Licenses
                .Where(l => l.ProviderId == providerId && !l.IsDeleted)
                .ToListAsync();
        }

        public async Task<IEnumerable<License>> GetExpiredLicensesAsync()
        {
            return await _context.Licenses
                .Where(l => !l.IsDeleted && l.ExpirationDate < DateTime.UtcNow)
                .ToListAsync();
        }

        public async Task<License?> GetByIdWithProviderAsync(int id)
        {
            return await _context.Licenses
                .Include(l => l.Provider)
                .FirstOrDefaultAsync(l => l.LicenseId == id && !l.IsDeleted);
        }

        public override async Task<IEnumerable<License>> GetAllAsync()
        {
            return await _context.Licenses
                .Include(l => l.Provider)
                .Where(l => !l.IsDeleted)
                .ToListAsync();
        }

        public async Task<bool> LicenseNumberExistsForProviderAsync(int providerId, string licenseNumber, int? excludeLicenseId = null)
        {
            return await _context.Licenses
                .IgnoreQueryFilters() // Include soft-deleted records for constraint validation
                .AnyAsync(l => l.ProviderId == providerId 
                    && l.LicenseNumber == licenseNumber 
                    && (excludeLicenseId == null || l.LicenseId != excludeLicenseId));
        }
    }
}
