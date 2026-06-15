using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;

namespace SusheelaAssessment.Application.Services;

/// <summary>
/// Service implementation for Provider business logic
/// </summary>
public class ProviderService : IProviderService
{
    private readonly IProviderRepository _repository;

    public ProviderService(IProviderRepository repository)
    {
        _repository = repository;
    }

    public async Task<ProviderDto?> GetProviderByIdAsync(int id)
    {
        var provider = await _repository.GetByIdAsync(id);
        if (provider == null)
            return null;

        return MapToDto(provider);
    }

    public async Task<IEnumerable<ProviderDto>> GetAllProvidersAsync()
    {
        var providers = await _repository.GetAllAsync();
        return providers.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<ProviderDto>> GetActiveProvidersAsync()
    {
        var providers = await _repository.GetActiveAsync();
        return providers.Select(MapToDto).ToList();
    }

    public async Task<ProviderDto> CreateProviderAsync(CreateProviderDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ProviderName))
            throw new ArgumentException("Provider name is required");

        var provider = new Provider
        {
            ProviderName = dto.ProviderName,
            County = dto.County,
            Status = dto.Status,
            CreatedDate = DateTime.UtcNow
        };

        await _repository.AddAsync(provider);
        return MapToDto(provider);
    }

    public async Task UpdateProviderAsync(int id, UpdateProviderDto dto)
    {
        var provider = await _repository.GetByIdAsync(id);
        if (provider == null)
            throw new KeyNotFoundException($"Provider with id {id} not found");

        provider.ProviderName = dto.ProviderName;
        provider.County = dto.County;
        provider.Status = dto.Status;

        await _repository.UpdateAsync(provider);
    }

    public async Task DeleteProviderAsync(int id)
    {
        if (!await _repository.ExistsAsync(id))
            throw new KeyNotFoundException($"Provider with id {id} not found");

        await _repository.DeleteAsync(id);
    }

    private static ProviderDto MapToDto(Provider provider)
    {
        return new ProviderDto
        {
            ProviderId = provider.ProviderId,
            ProviderName = provider.ProviderName,
            County = provider.County,
            Status = provider.Status,
            CreatedDate = provider.CreatedDate,
            LicenseCount = provider.Licenses?.Count ?? 0
        };
    }
}
