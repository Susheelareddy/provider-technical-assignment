using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Services
{
    public interface ILicenseService
    {
        Task<IEnumerable<License>> GetAllAsync();
        Task<License?> GetByIdAsync(int id);
        Task<License?> GetByIdWithProviderAsync(int id);
        Task<IEnumerable<License>> GetByProviderIdAsync(int providerId);
        Task<IEnumerable<License>> GetExpiredLicensesAsync();
        Task<License> CreateAsync(License license);
        Task<License> UpdateAsync(License license);
        Task SoftDeleteAsync(int id);
    }
}
