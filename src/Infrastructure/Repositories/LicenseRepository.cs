using Microsoft.EntityFrameworkCore;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;
using SusheelaAssessment.Infrastructure.Extensions;
using SusheelaAssessment.Infrastructure.Persistence;

namespace SusheelaAssessment.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for License entity with soft delete support
/// </summary>
public class LicenseRepository : ILicenseRepository
{
    private readonly AppDbContext _context;

    public LicenseRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<License?> GetByIdAsync(int id)
    {
        return await _context.Licenses
            .WhereNotDeleted()
            .Include(l => l.Provider)
            .FirstOrDefaultAsync(l => l.LicenseId == id);
    }

    public async Task<IEnumerable<License>> GetAllAsync()
    {
        return await _context.Licenses
            .WhereNotDeleted()
            .Include(l => l.Provider)
            .ToListAsync();
    }

    public async Task<IEnumerable<License>> GetByProviderIdAsync(int providerId)
    {
        return await _context.Licenses
            .WhereNotDeleted()
            .Where(l => l.ProviderId == providerId)
            .Include(l => l.Provider)
            .ToListAsync();
    }

    public async Task<IEnumerable<License>> GetActiveAsync()
    {
        return await _context.Licenses
            .WhereNotDeleted()
            .Where(l => l.LicenseStatus == "Active")
            .Include(l => l.Provider)
            .ToListAsync();
    }

    public async Task<IEnumerable<License>> GetExpiredAsync()
    {
        var today = DateTime.UtcNow.Date;
        return await _context.Licenses
            .WhereNotDeleted()
            .Where(l => l.ExpirationDate.Date < today)
            .Include(l => l.Provider)
            .ToListAsync();
    }

    public async Task<License?> GetByLicenseNumberAsync(string licenseNumber, int providerId)
    {
        return await _context.Licenses
            .WhereNotDeleted()
            .FirstOrDefaultAsync(l => l.LicenseNumber == licenseNumber && 
                                       l.ProviderId == providerId);
    }

    public async Task AddAsync(License license)
    {
        await _context.Licenses.AddAsync(license);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(License license)
    {
        _context.Licenses.Update(license);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var license = await GetByIdAsync(id);
        if (license != null)
        {
            _context.Licenses.Remove(license);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Licenses
            .WhereNotDeleted()
            .AnyAsync(l => l.LicenseId == id);
    }
}
