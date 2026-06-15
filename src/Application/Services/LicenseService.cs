using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;

namespace SusheelaAssessment.Application.Services;

/// <summary>
/// Service implementation for License business logic
/// </summary>
public class LicenseService : ILicenseService
{
    private readonly ILicenseRepository _repository;

    public LicenseService(ILicenseRepository repository)
    {
        _repository = repository;
    }

    public async Task<LicenseDto?> GetLicenseByIdAsync(int id)
    {
        var license = await _repository.GetByIdAsync(id);
        if (license == null)
            return null;

        return MapToDto(license);
    }

    public async Task<IEnumerable<LicenseDto>> GetAllLicensesAsync()
    {
        var licenses = await _repository.GetAllAsync();
        return licenses.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<LicenseDto>> GetLicensesByProviderIdAsync(int providerId)
    {
        var licenses = await _repository.GetByProviderIdAsync(providerId);
        return licenses.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<LicenseDto>> GetActiveLicensesAsync()
    {
        var licenses = await _repository.GetActiveAsync();
        return licenses.Select(MapToDto).ToList();
    }

    public async Task<IEnumerable<LicenseDto>> GetExpiredLicensesAsync()
    {
        var licenses = await _repository.GetExpiredAsync();
        return licenses.Select(MapToDto).ToList();
    }

    public async Task<LicenseDto> CreateLicenseAsync(CreateLicenseDto dto)
    {
        if (dto.ProviderId <= 0)
            throw new ArgumentException("Valid provider id is required");

        if (string.IsNullOrWhiteSpace(dto.LicenseNumber))
            throw new ArgumentException("License number is required");

        if (dto.ExpirationDate < DateTime.UtcNow)
            throw new ArgumentException("Expiration date cannot be in the past");

        var license = new License
        {
            ProviderId = dto.ProviderId,
            LicenseNumber = dto.LicenseNumber,
            LicenseStatus = dto.LicenseStatus,
            ExpirationDate = dto.ExpirationDate,
            CreatedDate = DateTime.UtcNow
        };

        await _repository.AddAsync(license);
        return MapToDto(license);
    }

    public async Task UpdateLicenseAsync(int id, UpdateLicenseDto dto)
    {
        var license = await _repository.GetByIdAsync(id);
        if (license == null)
            throw new KeyNotFoundException($"License with id {id} not found");

        license.LicenseNumber = dto.LicenseNumber;
        license.LicenseStatus = dto.LicenseStatus;
        license.ExpirationDate = dto.ExpirationDate;

        await _repository.UpdateAsync(license);
    }

    public async Task DeleteLicenseAsync(int id)
    {
        if (!await _repository.ExistsAsync(id))
            throw new KeyNotFoundException($"License with id {id} not found");

        await _repository.DeleteAsync(id);
    }

    private static LicenseDto MapToDto(License license)
    {
        return new LicenseDto
        {
            LicenseId = license.LicenseId,
            ProviderId = license.ProviderId,
            LicenseNumber = license.LicenseNumber,
            LicenseStatus = license.LicenseStatus,
            ExpirationDate = license.ExpirationDate,
            CreatedDate = license.CreatedDate,
            ProviderName = license.Provider?.ProviderName ?? string.Empty
        };
    }
}
