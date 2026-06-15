using ProviderAssignmentStarter.Data.Repositories;
using ProviderAssignmentStarter.Models;

namespace ProviderAssignmentStarter.Services
{
    public class ProviderService : IProviderService
    {
        private readonly IProviderRepository _repository;

        public ProviderService(IProviderRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<Provider>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<IEnumerable<Provider>> GetAllActiveAsync()
        {
            return await _repository.GetAllActiveAsync();
        }

        public async Task<Provider?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<Provider?> GetByIdWithLicensesAsync(int id)
        {
            return await _repository.GetByIdWithLicensesAsync(id);
        }

        public async Task<Provider> CreateAsync(Provider provider)
        {
            if (string.IsNullOrWhiteSpace(provider.ProviderName))
                throw new ArgumentException("Provider name is required.");
            
            if (string.IsNullOrWhiteSpace(provider.County))
                throw new ArgumentException("County is required.");

            provider.CreatedDate = DateTime.UtcNow;
            provider.ModifiedDate = DateTime.UtcNow;
            
            await _repository.AddAsync(provider);
            await _repository.SaveAsync();
            
            return provider;
        }

        public async Task<Provider> UpdateAsync(Provider provider)
        {
            var existingProvider = await _repository.GetByIdAsync(provider.ProviderId);
            if (existingProvider == null)
                throw new InvalidOperationException($"Provider with id {provider.ProviderId} not found.");

            existingProvider.ProviderName = provider.ProviderName;
            existingProvider.County = provider.County;
            existingProvider.Status = provider.Status;
            existingProvider.ModifiedDate = DateTime.UtcNow;

            await _repository.UpdateAsync(existingProvider);
            await _repository.SaveAsync();
            
            return existingProvider;
        }

        public async Task SoftDeleteAsync(int id)
        {
            var provider = await _repository.GetByIdAsync(id);
            if (provider == null)
                throw new InvalidOperationException($"Provider with id {id} not found.");

            await _repository.DeleteAsync(id);
            await _repository.SaveAsync();
        }

        public async Task<IEnumerable<Provider>> SearchByNameAsync(string name)
        {
            return await _repository.SearchByNameAsync(name);
        }
    }
}
