// Comprehensive tests for ProviderService with mocked repositories
using SusheelaAssessment.Application.DTOs;
using SusheelaAssessment.Application.Services;
using SusheelaAssessment.Domain.Entities;
using SusheelaAssessment.Domain.Interfaces;

namespace SusheelaAssessment.Tests.Application;

public class ProviderServiceTests
{
    private readonly Mock<IProviderRepository> _mockRepository;
    private readonly ProviderService _service;

    public ProviderServiceTests()
    {
        _mockRepository = new Mock<IProviderRepository>();
        _service = new ProviderService(_mockRepository.Object);
    }

    [Fact]
    public async Task GetProviderByIdAsync_WithValidId_ShouldReturnProvider()
    {
        // Arrange
        var provider = new Provider
        {
            ProviderId = 1,
            ProviderName = "Test Clinic",
            County = "Test County",
            Status = "Active",
            Licenses = new List<License>()
        };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(provider);

        // Act
        var result = await _service.GetProviderByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Test Clinic", result.ProviderName);
        Assert.Equal(1, result.ProviderId);
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
    }

    [Fact]
    public async Task GetProviderByIdAsync_WithInvalidId_ShouldReturnNull()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Provider?)null);

        // Act
        var result = await _service.GetProviderByIdAsync(999);

        // Assert
        Assert.Null(result);
        _mockRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
    }

    [Fact]
    public async Task GetAllProvidersAsync_ShouldReturnAllProviders()
    {
        // Arrange
        var providers = new List<Provider>
        {
            new Provider { ProviderId = 1, ProviderName = "Clinic 1", County = "County 1", Status = "Active", Licenses = new List<License>() },
            new Provider { ProviderId = 2, ProviderName = "Clinic 2", County = "County 2", Status = "Active", Licenses = new List<License>() }
        };
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(providers);

        // Act
        var result = await _service.GetAllProvidersAsync();

        // Assert
        Assert.Equal(2, result.Count());
        _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllProvidersAsync_ShouldReturnEmptyList_WhenNoProviders()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Provider>());

        // Act
        var result = await _service.GetAllProvidersAsync();

        // Assert
        Assert.Empty(result);
    }

    [Fact]
    public async Task GetActiveProvidersAsync_ShouldReturnOnlyActive()
    {
        // Arrange
        var providers = new List<Provider>
        {
            new Provider { ProviderId = 1, ProviderName = "Active", County = "County", Status = "Active", Licenses = new List<License>() }
        };
        _mockRepository.Setup(r => r.GetActiveAsync()).ReturnsAsync(providers);

        // Act
        var result = await _service.GetActiveProvidersAsync();

        // Assert
        Assert.Single(result);
        Assert.Equal("Active", result.First().Status);
    }

    [Fact]
    public async Task CreateProviderAsync_WithValidDto_ShouldCreateProvider()
    {
        // Arrange
        var createDto = new CreateProviderDto
        {
            ProviderName = "New Clinic",
            County = "New County",
            Status = "Pending"
        };

        Provider? capturedProvider = null;
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Provider>()))
            .Callback<Provider>(p => capturedProvider = p)
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateProviderAsync(createDto);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("New Clinic", result.ProviderName);
        Assert.Equal("New County", result.County);
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Provider>()), Times.Once);
    }

    [Fact]
    public async Task CreateProviderAsync_WithEmptyName_ShouldThrowException()
    {
        // Arrange
        var createDto = new CreateProviderDto
        {
            ProviderName = "",
            County = "County",
            Status = "Active"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateProviderAsync(createDto));
        _mockRepository.Verify(r => r.AddAsync(It.IsAny<Provider>()), Times.Never);
    }

    [Fact]
    public async Task CreateProviderAsync_WithWhitespaceName_ShouldThrowException()
    {
        // Arrange
        var createDto = new CreateProviderDto
        {
            ProviderName = "   ",
            County = "County",
            Status = "Active"
        };

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _service.CreateProviderAsync(createDto));
    }

    [Fact]
    public async Task UpdateProviderAsync_WithValidData_ShouldUpdate()
    {
        // Arrange
        var existingProvider = new Provider
        {
            ProviderId = 1,
            ProviderName = "Old Name",
            County = "Old County",
            Status = "Active",
            Licenses = new List<License>()
        };
        
        var updateDto = new UpdateProviderDto
        {
            ProviderName = "New Name",
            County = "New County",
            Status = "Inactive"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existingProvider);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Provider>())).Returns(Task.CompletedTask);

        // Act
        await _service.UpdateProviderAsync(1, updateDto);

        // Assert
        _mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
        _mockRepository.Verify(r => r.UpdateAsync(It.Is<Provider>(p => 
            p.ProviderName == "New Name" && 
            p.County == "New County" && 
            p.Status == "Inactive")), Times.Once);
    }

    [Fact]
    public async Task UpdateProviderAsync_WithInvalidId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        _mockRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Provider?)null);

        var updateDto = new UpdateProviderDto
        {
            ProviderName = "Name",
            County = "County",
            Status = "Active"
        };

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.UpdateProviderAsync(999, updateDto));
        _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Provider>()), Times.Never);
    }

    [Fact]
    public async Task DeleteProviderAsync_WithValidId_ShouldDelete()
    {
        // Arrange
        _mockRepository.Setup(r => r.ExistsAsync(1)).ReturnsAsync(true);
        _mockRepository.Setup(r => r.DeleteAsync(1)).Returns(Task.CompletedTask);

        // Act
        await _service.DeleteProviderAsync(1);

        // Assert
        _mockRepository.Verify(r => r.ExistsAsync(1), Times.Once);
        _mockRepository.Verify(r => r.DeleteAsync(1), Times.Once);
    }

    [Fact]
    public async Task DeleteProviderAsync_WithInvalidId_ShouldThrowKeyNotFoundException()
    {
        // Arrange
        _mockRepository.Setup(r => r.ExistsAsync(999)).ReturnsAsync(false);

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _service.DeleteProviderAsync(999));
        _mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
    }

    [Fact]
    public async Task GetProviderByIdAsync_ShouldMapToDto()
    {
        // Arrange
        var provider = new Provider
        {
            ProviderId = 1,
            ProviderName = "Test Clinic",
            County = "Test County",
            Status = "Active",
            CreatedDate = new DateTime(2026, 1, 1),
            Licenses = new List<License>
            {
                new License { LicenseId = 1, LicenseNumber = "LIC001", ProviderId = 1 }
            }
        };
        _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(provider);

        // Act
        var result = await _service.GetProviderByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal(1, result.ProviderId);
        Assert.Equal("Test Clinic", result.ProviderName);
        Assert.Equal("Test County", result.County);
        Assert.Equal("Active", result.Status);
        Assert.Equal(new DateTime(2026, 1, 1), result.CreatedDate);
        Assert.Equal(1, result.LicenseCount);
    }

    [Fact]
    public async Task UpdateProviderAsync_ShouldPreserveProviderId()
    {
        // Arrange
        var existingProvider = new Provider
        {
            ProviderId = 5,
            ProviderName = "Old",
            County = "Old",
            Status = "Active",
            Licenses = new List<License>()
        };
        
        var updateDto = new UpdateProviderDto
        {
            ProviderName = "New",
            County = "New",
            Status = "Inactive"
        };

        _mockRepository.Setup(r => r.GetByIdAsync(5)).ReturnsAsync(existingProvider);
        _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Provider>())).Returns(Task.CompletedTask);

        // Act
        await _service.UpdateProviderAsync(5, updateDto);

        // Assert
        _mockRepository.Verify(r => r.UpdateAsync(It.Is<Provider>(p => p.ProviderId == 5)), Times.Once);
    }

    [Fact]
    public async Task CreateProviderAsync_ShouldSetCreatedDate()
    {
        // Arrange
        var createDto = new CreateProviderDto
        {
            ProviderName = "New",
            County = "County",
            Status = "Active"
        };

        Provider? capturedProvider = null;
        _mockRepository.Setup(r => r.AddAsync(It.IsAny<Provider>()))
            .Callback<Provider>(p => capturedProvider = p)
            .Returns(Task.CompletedTask);

        // Act
        await _service.CreateProviderAsync(createDto);

        // Assert
        Assert.NotNull(capturedProvider);
        Assert.NotEqual(default(DateTime), capturedProvider.CreatedDate);
    }
}
