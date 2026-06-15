using Microsoft.EntityFrameworkCore;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;
using SusheelaAssessment.Infrastructure.Extensions;
using SusheelaAssessment.Infrastructure.Persistence;

namespace SusheelaAssessment.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for Provider entity with soft delete support
/// </summary>
public class ProviderRepository : IProviderRepository
{
    private readonly AppDbContext _context;

    public ProviderRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Provider?> GetByIdAsync(int id)
    {
        return await _context.Providers
            .WhereNotDeleted()
            .Include(p => p.Licenses)
            .FirstOrDefaultAsync(p => p.ProviderId == id);
    }

    public async Task<IEnumerable<Provider>> GetAllAsync()
    {
        return await _context.Providers
            .WhereNotDeleted()
            .Include(p => p.Licenses)
            .ToListAsync();
    }

    public async Task<IEnumerable<Provider>> GetActiveAsync()
    {
        return await _context.Providers
            .WhereNotDeleted()
            .Where(p => p.Status == "Active")
            .Include(p => p.Licenses)
            .ToListAsync();
    }

    public async Task<Provider?> GetByNameAsync(string name)
    {
        return await _context.Providers
            .WhereNotDeleted()
            .FirstOrDefaultAsync(p => p.ProviderName == name);
    }

    public async Task AddAsync(Provider provider)
    {
        await _context.Providers.AddAsync(provider);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Provider provider)
    {
        _context.Providers.Update(provider);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var provider = await GetByIdAsync(id);
        if (provider != null)
        {
            _context.Providers.Remove(provider);
            await _context.SaveChangesAsync();
        }
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _context.Providers
            .WhereNotDeleted()
            .AnyAsync(p => p.ProviderId == id);
    }
}
