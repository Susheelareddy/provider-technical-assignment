using SusheelaAssessment.Domain.Entities;

namespace SusheelaAssessment.Domain.Interfaces;

/// <summary>
/// Repository interface for License entity
/// </summary>
public interface ILicenseRepository
{
    Task<License?> GetByIdAsync(int id);
    Task<IEnumerable<License>> GetAllAsync();
    Task<IEnumerable<License>> GetByProviderIdAsync(int providerId);
    Task<IEnumerable<License>> GetActiveAsync();
    Task<IEnumerable<License>> GetExpiredAsync();
    Task<License?> GetByLicenseNumberAsync(string licenseNumber, int providerId);
    Task AddAsync(License license);
    Task UpdateAsync(License license);
    Task DeleteAsync(int id);
    Task<bool> ExistsAsync(int id);
}
