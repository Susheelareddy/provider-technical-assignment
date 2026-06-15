using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Data.Repositories
{
    public interface IProviderRepository : IRepository<Provider>
    {
        Task<IEnumerable<Provider>> GetAllActiveAsync();
        Task<Provider?> GetByIdWithLicensesAsync(int id);
        Task<IEnumerable<Provider>> SearchByNameAsync(string name);
    }
}
