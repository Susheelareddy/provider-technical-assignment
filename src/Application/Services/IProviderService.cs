using SusheelaAssessment.Application.DTOs;

namespace SusheelaAssessment.Application.Services;

/// <summary>
/// Service interface for Provider business logic
/// </summary>
public interface IProviderService
{
    Task<ProviderDto?> GetProviderByIdAsync(int id);
    Task<IEnumerable<ProviderDto>> GetAllProvidersAsync();
    Task<IEnumerable<ProviderDto>> GetActiveProvidersAsync();
    Task<ProviderDto> CreateProviderAsync(CreateProviderDto dto);
    Task UpdateProviderAsync(int id, UpdateProviderDto dto);
    Task DeleteProviderAsync(int id);
}
