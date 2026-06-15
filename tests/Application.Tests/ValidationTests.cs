// Validation and error handling tests for services
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;

namespace SusheelaAssessment.Tests.Application;

public class ProviderServiceValidationTests
{
    private readonly Mock<IProviderRepository> _mockRepository;
    private readonly ProviderService _service;

    public ProviderServiceValidationTests()
    {
        _mockRepository = new Mock<IProviderRepository>();
        _service = new ProviderService(_mockRepository.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public async Task CreateProviderAsync_WithVariousInvalidNames_ShouldThrow(string invalidName)
    {
        // Arrange
        var createDto = new CreateProviderDto
        {
            ProviderName = invalidName,
            County = "County",
            Status = "Active"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateProviderAsync(createDto));
    }

    [Fact]
    public async Task CreateProviderAsync_WithValidNameVariations_ShouldSucceed()
    {
        // Arrange
        var validNames = new[] { "A", "AB", "Provider Name", "Provider-123", "Provider & Co" };

        foreach (var name in validNames)
        {
            var createDto = new CreateProviderDto
            {
                ProviderName = name,
                County = "County",
                Status = "Active"
            };

            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Provider>())).Returns(Task.CompletedTask);

            // Act
            var result = await _service.CreateProviderAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(name, result.ProviderName);
        }
    }

    [Fact]
    public async Task UpdateProviderAsync_WithNullDto_ShouldHandleGracefully()
    {
        // Arrange
        var provider = new Provider { ProviderId = 1, ProviderName = "Test" };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(provider);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentNullException>(() => 
            _service.UpdateProviderAsync(1, null!));
    }

    [Fact]
    public async Task UpdateProviderAsync_WithEmptyName_ShouldThrow()
    {
        // Arrange
        var provider = new Provider { ProviderId = 1, ProviderName = "Test" };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(provider);

        var updateDto = new UpdateProviderDto
        {
            ProviderName = "",
            County = "County",
            Status = "Active"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.UpdateProviderAsync(1, updateDto));
    }

    [Fact]
    public async Task DeleteProviderAsync_WithNegativeId_ShouldThrow()
    {
        // Arrange & Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => 
            _service.DeleteProviderAsync(-1));
    }
}

/// <summary>
/// Validation and error handling tests for LicenseService
/// </summary>
public class LicenseServiceValidationTests
{
    private readonly Mock<ILicenseRepository> _mockRepository;
    private readonly LicenseService _service;

    public LicenseServiceValidationTests()
    {
        _mockRepository = new Mock<ILicenseRepository>();
        _service = new LicenseService(_mockRepository.Object);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t")]
    public async Task CreateLicenseAsync_WithVariousInvalidLicenseNumbers_ShouldThrow(string invalidNumber)
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = invalidNumber,
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateLicenseAsync(createDto));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task CreateLicenseAsync_WithInvalidProviderId_ShouldThrow(int providerId)
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = providerId,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateLicenseAsync(createDto));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(100)]
    public async Task CreateLicenseAsync_WithValidProviderIds_ShouldSucceed(int providerId)
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = providerId,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<License>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateLicenseAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(providerId, result.ProviderId);
    }

    [Fact]
    public async Task CreateLicenseAsync_WithExpirationDateToday_ShouldThrow()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.Date
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateLicenseAsync(createDto));
    }

    [Fact]
    public async Task CreateLicenseAsync_WithExpirationOneHourAgo_ShouldThrow()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddHours(-1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.CreateLicenseAsync(createDto));
    }

    [Fact]
    public async Task CreateLicenseAsync_WithExpirationOneDayFromNow_ShouldSucceed()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddDays(1)
        };

        _mockRepository.Setup(r => r.AddAsync(It.IsAny<License>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateLicenseAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(DateTime.UtcNow.AddDays(1).Date, result.ExpirationDate.Date);
    }

    [Fact]
    public async Task UpdateLicenseAsync_WithEmptyLicenseNumber_ShouldThrow()
    {
        // Arrange
        var existingLicense = new License
        {
            LicenseId = 1,
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingLicense);

        var updateDto = new UpdateLicenseDto
        {
            LicenseNumber = "",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.UpdateLicenseAsync(1, updateDto));
    }

    [Fact]
    public async Task UpdateLicenseAsync_WithPastExpirationDate_ShouldThrow()
    {
        // Arrange
        var existingLicense = new License
        {
            LicenseId = 1,
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingLicense);

        var updateDto = new UpdateLicenseDto
        {
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddMonths(-1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => 
            _service.UpdateLicenseAsync(1, updateDto));
    }

    [Fact]
    public async Task GetLicensesByProviderIdAsync_WithZeroProviderId_ShouldReturnEmpty()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByProviderIdAsync(0)).ReturnsAsync(new List<License>());

        // Act
        var result = await _service.GetLicensesByProviderIdAsync(0);

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetLicensesByProviderIdAsync_WithNonExistentProvider_ShouldReturnEmpty()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByProviderIdAsync(999)).ReturnsAsync(new List<License>());

        // Act
        var result = await _service.GetLicensesByProviderIdAsync(999);

        // Assert
        Assert.Empty(result);
    }
}
