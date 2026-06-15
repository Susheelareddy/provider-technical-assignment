using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Services
{
    public interface IProviderService
    {
        Task<IEnumerable<Provider>> GetAllAsync();
        Task<IEnumerable<Provider>> GetAllActiveAsync();
        Task<Provider?> GetByIdAsync(int id);
        Task<Provider?> GetByIdWithLicensesAsync(int id);
        Task<Provider> CreateAsync(Provider provider);
        Task<Provider> UpdateAsync(Provider provider);
        Task SoftDeleteAsync(int id);
        Task<IEnumerable<Provider>> SearchByNameAsync(string name);
    }
}
