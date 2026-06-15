using Microsoft.EntityFrameworkCore;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Data.Repositories
{
    public class ProviderRepository : Repository<Provider>, IProviderRepository
    {
        private readonly AppDbContext _context;

        public ProviderRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Provider>> GetAllActiveAsync()
        {
            return await _context.Providers
                .Where(p => !p.IsDeleted)
                .ToListAsync();
        }

        public async Task<Provider?> GetByIdWithLicensesAsync(int id)
        {
            return await _context.Providers
                .Include(p => p.Licenses)
                .FirstOrDefaultAsync(p => p.ProviderId == id && !p.IsDeleted);
        }

        public async Task<IEnumerable<Provider>> SearchByNameAsync(string name)
        {
            return await _context.Providers
                .Where(p => !p.IsDeleted && p.ProviderName.Contains(name))
                .ToListAsync();
        }
    }
}
