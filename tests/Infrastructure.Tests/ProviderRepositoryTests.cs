// Comprehensive tests for ProviderRepository with soft delete validation
using Microsoft.EntityFrameworkCore;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Infrastructure.Persistence;
using SusheelaAssessment.Infrastructure.Repositories;

namespace SusheelaAssessment.Tests.Infrastructure;

public class ProviderRepositoryTests : IAsyncLifetime
{
    private AppDbContext _context = null!;
    private ProviderRepository _repository = null!;

    public async Task InitializeAsync()
    {
        // Setup in-memory SQLite database
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        _context = new AppDbContext(options);
        await _context.Database.OpenConnectionAsync();
        await _context.Database.EnsureCreatedAsync();
        _repository = new ProviderRepository(_context);
    }

    public async Task DisposeAsync()
    {
        await _context.Database.CloseConnectionAsync();
        _context.Dispose();
    }

    [Fact]
    public async Task AddAsync_ShouldPersistProvider()
    {
        // Arrange
        var provider = new Provider
        {
            ProviderName = "Test Clinic",
            County = "Test County",
            Status = "Active"
        };

        // Act
        await _repository.AddAsync(provider);

        // Assert
        var retrieved = await _repository.GetByIdAsync(provider.ProviderId);
        Assert.NotNull(retrieved);
        Assert.Equal("Test Clinic", retrieved.ProviderName);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnOnlyNonDeletedProviders()
    {
        // Arrange
        var provider1 = new Provider { ProviderName = "Provider 1", County = "County 1", Status = "Active" };
        var provider2 = new Provider { ProviderName = "Provider 2", County = "County 2", Status = "Active" };

        await _repository.AddAsync(provider1);
        await _repository.AddAsync(provider2);

        // Soft delete provider2
        provider2.IsDeleted = true;
        provider2.DeletedDate = DateTime.UtcNow;
        await _repository.UpdateAsync(provider2);

        // Act
        var providers = await _repository.GetAllAsync();

        // Assert
        Assert.Single(providers);
        Assert.Equal("Provider 1", providers.First().ProviderName);
    }

    [Fact]
    public async Task DeleteAsync_ShouldSoftDeleteProvider()
    {
        // Arrange
        var provider = new Provider { ProviderName = "To Delete", County = "County", Status = "Active" };
        await _repository.AddAsync(provider);
        var id = provider.ProviderId;

        // Act
        await _repository.DeleteAsync(id);

        // Assert - provider should be soft deleted
        var fromDb = _context.Providers.FirstOrDefault(p => p.ProviderId == id);
        Assert.NotNull(fromDb);
        Assert.True(fromDb.IsDeleted);
        Assert.NotNull(fromDb.DeletedDate);

        // provider should not be returned by GetAllAsync
        var allProviders = await _repository.GetAllAsync();
        Assert.DoesNotContain(allProviders, p => p.ProviderId == id);
    }

    [Fact]
    public async Task GetActiveAsync_ShouldReturnOnlyActiveProviders()
    {
        // Arrange
        var active = new Provider { ProviderName = "Active", County = "County", Status = "Active" };
        var inactive = new Provider { ProviderName = "Inactive", County = "County", Status = "Inactive" };
        var pending = new Provider { ProviderName = "Pending", County = "County", Status = "Pending" };

        await _repository.AddAsync(active);
        await _repository.AddAsync(inactive);
        await _repository.AddAsync(pending);

        // Act
        var activeProviders = await _repository.GetActiveAsync();

        // Assert
        Assert.Single(activeProviders);
        Assert.Equal("Active", activeProviders.First().ProviderName);
    }

    [Fact]
    public async Task GetByNameAsync_ShouldFindProviderByName()
    {
        // Arrange
        var provider = new Provider { ProviderName = "Specific Clinic", County = "County", Status = "Active" };
        await _repository.AddAsync(provider);

        // Act
        var found = await _repository.GetByNameAsync("Specific Clinic");

        // Assert
        Assert.NotNull(found);
        Assert.Equal("Specific Clinic", found.ProviderName);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrueForValidId()
    {
        // Arrange
        var provider = new Provider { ProviderName = "Exists", County = "County", Status = "Active" };
        await _repository.AddAsync(provider);

        // Act & Assert
        Assert.True(await _repository.ExistsAsync(provider.ProviderId));
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnFalseForDeletedProvider()
    {
        // Arrange
        var provider = new Provider { ProviderName = "Deleted", County = "County", Status = "Active" };
        await _repository.AddAsync(provider);
        var id = provider.ProviderId;

        // Soft delete
        await _repository.DeleteAsync(id);

        // Act & Assert
        Assert.False(await _repository.ExistsAsync(id));
    }

    [Fact]
    public async Task UpdateAsync_ShouldUpdateProviderData()
    {
        // Arrange
        var provider = new Provider { ProviderName = "Original", County = "County 1", Status = "Active" };
        await _repository.AddAsync(provider);

        // Act
        provider.ProviderName = "Updated";
        provider.County = "County 2";
        await _repository.UpdateAsync(provider);

        // Assert
        var updated = await _repository.GetByIdAsync(provider.ProviderId);
        Assert.NotNull(updated);
        Assert.Equal("Updated", updated.ProviderName);
        Assert.Equal("County 2", updated.County);
    }

    [Fact]
    public async Task GetByIdAsync_ShouldNotReturnDeletedProvider()
    {
        // Arrange
        var provider = new Provider { ProviderName = "Test", County = "County", Status = "Active" };
        await _repository.AddAsync(provider);
        var id = provider.ProviderId;

        // Act - delete the provider
        await _repository.DeleteAsync(id);

        // Assert
        var retrieved = await _repository.GetByIdAsync(id);
        Assert.Null(retrieved);
    }

    [Fact]
    public async Task SoftDelete_ShouldPreserveAuditTrail()
    {
        // Arrange
        var provider = new Provider { ProviderName = "Audit Test", County = "County", Status = "Active" };
        await _repository.AddAsync(provider);
        var id = provider.ProviderId;

        // Act
        await _repository.DeleteAsync(id);

        // Assert - check in raw database query
        var deletedRecord = _context.Providers.IgnoreQueryFilters().FirstOrDefault(p => p.ProviderId == id);
        Assert.NotNull(deletedRecord);
        Assert.True(deletedRecord.IsDeleted);
        Assert.NotNull(deletedRecord.DeletedDate);
    }
}

