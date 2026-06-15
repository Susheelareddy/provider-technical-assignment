using SusheelaAssessment.Application.DTOs;

namespace SusheelaAssessment.Application.Services;

/// <summary>
/// Service interface for License business logic
/// </summary>
public interface ILicenseService
{
    Task<LicenseDto?> GetLicenseByIdAsync(int id);
    Task<IEnumerable<LicenseDto>> GetAllLicensesAsync();
    Task<IEnumerable<LicenseDto>> GetLicensesByProviderIdAsync(int providerId);
    Task<IEnumerable<LicenseDto>> GetActiveLicensesAsync();
    Task<IEnumerable<LicenseDto>> GetExpiredLicensesAsync();
    Task<LicenseDto> CreateLicenseAsync(CreateLicenseDto dto);
    Task UpdateLicenseAsync(int id, UpdateLicenseDto dto);
    Task DeleteLicenseAsync(int id);
}
