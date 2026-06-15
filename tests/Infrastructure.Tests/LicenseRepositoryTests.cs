// Comprehensive tests for LicenseRepository with soft delete validation
using Microsoft.EntityFrameworkCore;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Infrastructure.Persistence;
using SusheelaAssessment.Infrastructure.Repositories;

namespace SusheelaAssessment.Tests.Infrastructure;

public class LicenseRepositoryTests : IAsyncLifetime
{
    private AppDbContext _context = null!;
    private ProviderRepository _providerRepository = null!;
    private LicenseRepository _licenseRepository = null!;
    private Provider _testProvider = null!;

    public async Task InitializeAsync()
    {
        // Setup in-memory SQLite database
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite("Data Source=:memory:")
            .Options;

        _context = new AppDbContext(options);
        await _context.Database.OpenConnectionAsync();
        await _context.Database.EnsureCreatedAsync();
        _providerRepository = new ProviderRepository(_context);
        _licenseRepository = new LicenseRepository(_context);

        // Create test provider
        _testProvider = new Provider
        {
            ProviderName = "Test Provider",
            County = "Test County",
            Status = "Active"
        };
        await _providerRepository.AddAsync(_testProvider);
    }

    public async Task DisposeAsync()
    {
        await _context.Database.CloseConnectionAsync();
        _context.Dispose();
    }

    [Fact]
    public async Task AddAsync_ShouldPersistLicense()
    {
        // Arrange
        var license = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act
        await _licenseRepository.AddAsync(license);

        // Assert
        var retrieved = await _licenseRepository.GetByIdAsync(license.LicenseId);
        Assert.NotNull(retrieved);
        Assert.Equal("LIC001", retrieved.LicenseNumber);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnOnlyNonDeletedLicenses()
    {
        // Arrange
        var license1 = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        var license2 = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC002",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        await _licenseRepository.AddAsync(license1);
        await _licenseRepository.AddAsync(license2);

        // Soft delete license2
        license2.IsDeleted = true;
        license2.DeletedDate = DateTime.UtcNow;
        await _licenseRepository.UpdateAsync(license2);

        // Act
        var licenses = await _licenseRepository.GetAllAsync();

        // Assert
        Assert.Single(licenses);
        Assert.Equal("LIC001", licenses.First().LicenseNumber);
    }

    [Fact]
    public async Task DeleteAsync_ShouldSoftDeleteLicense()
    {
        // Arrange
        var license = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC003",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        await _licenseRepository.AddAsync(license);
        var id = license.LicenseId;

        // Act
        await _licenseRepository.DeleteAsync(id);

        // Assert - license should be soft deleted
        var fromDb = _context.Licenses.FirstOrDefault(l => l.LicenseId == id);
        Assert.NotNull(fromDb);
        Assert.True(fromDb.IsDeleted);
        Assert.NotNull(fromDb.DeletedDate);

        // license should not be returned by GetAllAsync
        var allLicenses = await _licenseRepository.GetAllAsync();
        Assert.DoesNotContain(allLicenses, l => l.LicenseId == id);
    }

    [Fact]
    public async Task GetByProviderIdAsync_ShouldReturnLicensesForProvider()
    {
        // Arrange
        var license1 = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC004",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        var license2 = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC005",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        await _licenseRepository.AddAsync(license1);
        await _licenseRepository.AddAsync(license2);

        // Act
        var licenses = await _licenseRepository.GetByProviderIdAsync(_testProvider.ProviderId);

        // Assert
        Assert.Equal(2, licenses.Count());
    }

    [Fact]
    public async Task GetActiveAsync_ShouldReturnOnlyActiveLicenses()
    {
        // Arrange
        var active = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC006",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        var suspended = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC007",
            LicenseStatus = "Suspended",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        var expired = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC008",
            LicenseStatus = "Expired",
            ExpirationDate = DateTime.UtcNow.AddMonths(-1)
        };

        await _licenseRepository.AddAsync(active);
        await _licenseRepository.AddAsync(suspended);
        await _licenseRepository.AddAsync(expired);

        // Act
        var activeLicenses = await _licenseRepository.GetActiveAsync();

        // Assert
        Assert.Single(activeLicenses);
        Assert.Equal("LIC006", activeLicenses.First().LicenseNumber);
    }

    [Fact]
    public async Task GetExpiredAsync_ShouldReturnOnlyExpiredLicenses()
    {
        // Arrange
        var active = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC009",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        var expired = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC010",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddMonths(-1)
        };

        await _licenseRepository.AddAsync(active);
        await _licenseRepository.AddAsync(expired);

        // Act
        var expiredLicenses = await _licenseRepository.GetExpiredAsync();

        // Assert
        Assert.Single(expiredLicenses);
        Assert.Equal("LIC010", expiredLicenses.First().LicenseNumber);
    }

    [Fact]
    public async Task GetByLicenseNumberAsync_ShouldFindLicenseByNumberAndProvider()
    {
        // Arrange
        var license = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "UNIQUE-123",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        await _licenseRepository.AddAsync(license);

        // Act
        var found = await _licenseRepository.GetByLicenseNumberAsync("UNIQUE-123", _testProvider.ProviderId);

        // Assert
        Assert.NotNull(found);
        Assert.Equal("UNIQUE-123", found.LicenseNumber);
    }

    [Fact]
    public async Task ExistsAsync_ShouldReturnTrueForValidId()
    {
        // Arrange
        var license = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC011",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        await _licenseRepository.AddAsync(license);

        // Act & Assert
        Assert.True(await _licenseRepository.ExistsAsync(license.LicenseId));
    }

    [Fact]
    public async Task SoftDelete_ShouldPreserveAuditTrail()
    {
        // Arrange
        var license = new License
        {
            ProviderId = _testProvider.ProviderId,
            LicenseNumber = "LIC012",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        await _licenseRepository.AddAsync(license);
        var id = license.LicenseId;

        // Act
        await _licenseRepository.DeleteAsync(id);

        // Assert - check in raw database query
        var deletedRecord = _context.Licenses.IgnoreQueryFilters().FirstOrDefault(l => l.LicenseId == id);
        Assert.NotNull(deletedRecord);
        Assert.True(deletedRecord.IsDeleted);
        Assert.NotNull(deletedRecord.DeletedDate);
    }
}
