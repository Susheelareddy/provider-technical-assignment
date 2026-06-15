using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Data.Repositories
{
    public interface ILicenseRepository : IRepository<License>
    {
        Task<IEnumerable<License>> GetByProviderIdAsync(int providerId);
        Task<IEnumerable<License>> GetExpiredLicensesAsync();
        Task<License?> GetByIdWithProviderAsync(int id);
        Task<bool> LicenseNumberExistsForProviderAsync(int providerId, string licenseNumber, int? excludeLicenseId = null);
    }
}
