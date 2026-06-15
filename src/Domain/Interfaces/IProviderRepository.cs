using SusheelaAssessment.Domain.Entities;

namespace SusheelaAssessment.Domain.Interfaces;

/// <summary>
/// Repository interface for Provider entity
/// </summary>
public interface IProviderRepository
{
    Task<Provider?> GetByIdAsync(int id);
    Task<IEnumerable<Provider>> GetAllAsync();
    Task<IEnumerable<Provider>> GetActiveAsync();
    Task<Provider?> GetByNameAsync(string name);
    Task AddAsync(Provider provider);
    Task UpdateAsync(Provider provider);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
