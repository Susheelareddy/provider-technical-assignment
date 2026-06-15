using ProviderAssignmentStarter.Data.Repositories;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Services
{
    public class LicenseService : ILicenseService
    {
        private readonly ILicenseRepository _repository;

        public LicenseService(ILicenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<License>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<License?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<License?> GetByIdWithProviderAsync(int id)
        {
            return await _repository.GetByIdWithProviderAsync(id);
        }

        public async Task<IEnumerable<License>> GetByProviderIdAsync(int providerId)
        {
            return await _repository.GetByProviderIdAsync(providerId);
        }

        public async Task<IEnumerable<License>> GetExpiredLicensesAsync()
        {
            return await _repository.GetExpiredLicensesAsync();
        }

        public async Task<License> CreateAsync(License license)
        {
            if (license.ProviderId <= 0)
                throw new ArgumentException("Valid provider id is required.");
            
            if (string.IsNullOrWhiteSpace(license.LicenseNumber))
                throw new ArgumentException("License number is required.");

            // Check for duplicate license number for the same provider
            var licenseExists = await _repository.LicenseNumberExistsForProviderAsync(license.ProviderId, license.LicenseNumber);
            if (licenseExists)
                throw new InvalidOperationException($"License number '{license.LicenseNumber}' already exists for this provider.");

            license.CreatedDate = DateTime.UtcNow;
            license.ModifiedDate = DateTime.UtcNow;
            
            await _repository.AddAsync(license);
            await _repository.SaveAsync();
            
            return license;
        }

        public async Task<License> UpdateAsync(License license)
        {
            var existingLicense = await _repository.GetByIdAsync(license.LicenseId);
            if (existingLicense == null)
                throw new InvalidOperationException($"License with id {license.LicenseId} not found.");

            // Check for duplicate license number if it changed
            if (existingLicense.LicenseNumber != license.LicenseNumber)
            {
                var licenseExists = await _repository.LicenseNumberExistsForProviderAsync(license.ProviderId, license.LicenseNumber, license.LicenseId);
                if (licenseExists)
                    throw new InvalidOperationException($"License number '{license.LicenseNumber}' already exists for this provider.");
            }

            existingLicense.LicenseNumber = license.LicenseNumber;
            existingLicense.LicenseStatus = license.LicenseStatus;
            existingLicense.ExpirationDate = license.ExpirationDate;
            existingLicense.ModifiedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(existingLicense);
            await _repository.SaveAsync();
            
            return existingLicense;
        }

        public async Task SoftDeleteAsync(int id)
        {
            var license = await _repository.GetByIdAsync(id);
            if (license == null)
                throw new InvalidOperationException($"License with id {id} not found.");

            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
        }
    }
}
