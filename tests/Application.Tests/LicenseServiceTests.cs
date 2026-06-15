// Comprehensive tests for LicenseService with mocked repositories
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;

namespace SusheelaAssessment.Tests.Application;

public class LicenseServiceTests
{
    private readonly Mock<ILicenseRepository> _mockRepository;
    private readonly LicenseService _service;

    public LicenseServiceTests()
    {
        _mockRepository = new Mock<ILicenseRepository>();
        _service = new LicenseService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetLicenseByIdAsync_WithValidId_ShouldReturnLicense()
    {
        // Arrange
        var license = new License
        {
            LicenseId = 1,
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1),
            Provider = new Provider { ProviderId = 1, ProviderName = "Test Clinic" }
        };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(license);

        // Act
        var result = await _service.GetLicenseByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("LIC001", result.LicenseNumber);
        Assert.Equal(1, result.LicenseId);
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetLicenseByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((License?)null);

        // Act
        var result = await _service.GetLicenseByIdAsync(999);

        // Assert
        Assert.Null(result);
    }

    [Fact]
    public async Task GetAllLicensesAsync_ShouldReturnAllLicenses()
    {
        // Arrange
        var licenses = new List<License>
        {
            new License { LicenseId = 1, ProviderId = 1, LicenseNumber = "LIC001", LicenseStatus = "Active", ExpirationDate = DateTime.UtcNow.AddYears(1) },
            new License { LicenseId = 2, ProviderId = 1, LicenseNumber = "LIC002", LicenseStatus = "Active", ExpirationDate = DateTime.UtcNow.AddYears(1) }
        };
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(licenses);

        // Act
        var result = await _service.GetAllLicensesAsync();

        // Assert
        Assert.Equal(2, result.Count());
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetLicensesByProviderIdAsync_ShouldReturnProviderLicenses()
    {
        // Arrange
        var licenses = new List<License>
        {
            new License { LicenseId = 1, ProviderId = 1, LicenseNumber = "LIC001", LicenseStatus = "Active", ExpirationDate = DateTime.UtcNow.AddYears(1) },
            new License { LicenseId = 2, ProviderId = 1, LicenseNumber = "LIC002", LicenseStatus = "Active", ExpirationDate = DateTime.UtcNow.AddYears(1) }
        };
        _mockRepository.Setup(r => r.GetByProviderIdAsync(1)).ReturnsAsync(licenses);

        // Act
        var result = await _service.GetLicensesByProviderIdAsync(1);

        // Assert
        Assert.Equal(2, result.Count());
    }

    [Fact]
    public async Task GetActiveLicensesAsync_ShouldReturnOnlyActive()
    {
        // Arrange
        var licenses = new List<License>
        {
            new License { LicenseId = 1, ProviderId = 1, LicenseNumber = "LIC001", LicenseStatus = "Active", ExpirationDate = DateTime.UtcNow.AddYears(1) }
        };
        _mockRepository.Setup(r => r.GetActiveAsync()).ReturnsAsync(licenses);

        // Act
        var result = await _service.GetActiveLicensesAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Active", result.First().LicenseStatus);
    }

    [Fact]
    public async Task GetExpiredLicensesAsync_ShouldReturnExpired()
    {
        // Arrange
        var licenses = new List<License>
        {
            new License { LicenseId = 1, ProviderId = 1, LicenseNumber = "LIC001", LicenseStatus = "Active", ExpirationDate = DateTime.UtcNow.AddMonths(-1) }
        };
        _mockRepository.Setup(r => r.GetExpiredAsync()).ReturnsAsync(licenses);

        // Act
        var result = await _service.GetExpiredLicensesAsync();

        // Assert
        Assert.Single(result);
    }

    [Fact]
    public async Task CreateLicenseAsync_WithValidDto_ShouldCreateLicense()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC003",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        License? capturedLicense = null;
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<License>()))
            .Callback<License>(l => capturedLicense = l)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateLicenseAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("LIC003", result.LicenseNumber);
        Assert.Equal(1, result.ProviderId);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<License>()), Times.Once);
    }

    [Fact]
    public async Task CreateLicenseAsync_WithInvalidProviderId_ShouldThrowException()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 0,
            LicenseNumber = "LIC003",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateLicenseAsync(createDto));
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<License>()), Times.Never);
    }

    [Fact]
    public async Task CreateLicenseAsync_WithEmptyLicenseNumber_ShouldThrowException()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateLicenseAsync(createDto));
    }

    [Fact]
    public async Task CreateLicenseAsync_WithExpirationInPast_ShouldThrowException()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC003",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddMonths(-1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateLicenseAsync(createDto));
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<License>()), Times.Never);
    }

    [Fact]
    public async Task UpdateLicenseAsync_WithValidData_ShouldUpdate()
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
        
        var updateDto = new UpdateLicenseDto
        {
            LicenseNumber = "LIC001-UPDATED",
            LicenseStatus = "Suspended",
            ExpirationDate = DateTime.UtcNow.AddYears(2)
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingLicense);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<License>())).Returns(Task.CompletedTask);

        // Act
        await _service.UpdateLicenseAsync(1, updateDto);

        // Assert
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.Is<License>(l => 
            l.LicenseNumber == "LIC001-UPDATED" && 
            l.LicenseStatus == "Suspended")), Times.Once);
    }

    [Fact]
    public async Task UpdateLicenseAsync_WithInvalidId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((License?)null);

        var updateDto = new UpdateLicenseDto
        {
            LicenseNumber = "LIC",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateLicenseAsync(999, updateDto));
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<License>()), Times.Never);
    }

    [Fact]
    public async Task DeleteLicenseAsync_WithValidId_ShouldDelete()
    {
        // Arrange
        _mockRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _mockRepository.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        await _service.DeleteLicenseAsync(1);

        // Assert
        _mockRepository.Verify(r => r.ExistsAsync(1), Times.Once);
        _mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteLicenseAsync_WithInvalidId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        _mockRepository.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteLicenseAsync(999));
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetLicenseByIdAsync_ShouldMapToDto()
    {
        // Arrange
        var expirationDate = DateTime.UtcNow.AddYears(1);
        var license = new License
        {
            LicenseId = 1,
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = expirationDate,
            CreatedDate = new DateTime(2026, 1, 1),
            Provider = new Provider { ProviderId = 1, ProviderName = "Test Clinic" }
        };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(license);

        // Act
        var result = await _service.GetLicenseByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.LicenseId);
        Assert.Equal(1, result.ProviderId);
        Assert.Equal("LIC001", result.LicenseNumber);
        Assert.Equal("Active", result.LicenseStatus);
        Assert.Equal(expirationDate, result.ExpirationDate);
        Assert.Equal("Test Clinic", result.ProviderName);
    }

    [Fact]
    public async Task CreateLicenseAsync_ShouldSetCreatedDate()
    {
        // Arrange
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        License? capturedLicense = null;
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<License>()))
            .Callback<License>(l => capturedLicense = l)
            .Returns(Task.CompletedTask);

        // Act
        await _service.CreateLicenseAsync(createDto);

        // Assert
        Assert.NotNull(capturedLicense);
        Assert.NotEqual(default(DateTime), capturedLicense.CreatedDate);
    }

    [Fact]
    public async Task UpdateLicenseAsync_ShouldPreserveLicenseId()
    {
        // Arrange
        var existingLicense = new License
        {
            LicenseId = 5,
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };
        
        var updateDto = new UpdateLicenseDto
        {
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = DateTime.UtcNow.AddYears(1)
        };

        _mockRepository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existingLicense);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<License>())).Returns(Task.CompletedTask);

        // Act
        await _service.UpdateLicenseAsync(5, updateDto);

        // Assert
        _mockRepository.Verify(r => r.UpdateAsync(It.Is<License>(l => l.LicenseId == 5)), Times.Once);
    }

    [Fact]
    public async Task CreateLicenseAsync_WithFutureExpiration_ShouldSucceed()
    {
        // Arrange
        var futureDate = DateTime.UtcNow.AddYears(2);
        var createDto = new CreateLicenseDto
        {
            ProviderId = 1,
            LicenseNumber = "LIC001",
            LicenseStatus = "Active",
            ExpirationDate = futureDate
        };

        License? capturedLicense = null;
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<License>()))
            .Callback<License>(l => capturedLicense = l)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateLicenseAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(futureDate, result.ExpirationDate);
    }
}
