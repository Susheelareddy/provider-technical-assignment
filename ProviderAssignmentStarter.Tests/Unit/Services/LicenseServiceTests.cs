using Xunit;
using Moq;
using FluentAssertions;
using ProviderAssignmentStarter.Data.Repositories;
using ProviderAssignmentStarter.Models;
using ProviderAssignmentStarter.Services;

namespace ProviderAssignmentStarter.Tests.Unit.Services
{
    public class LicenseServiceTests
    {
        private readonly Mock<ILicenseRepository> _mockRepository;
        private readonly LicenseService _licenseService;

        public LicenseServiceTests()
        {
            _mockRepository = new Mock<ILicenseRepository>();
            _licenseService = new LicenseService(_mockRepository.Object);
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllLicenses()
        {
            // Arrange
            var licenses = new List<License>
            {
                new() { LicenseId = 1, LicenseNumber = "LIC-001", ProviderId = 1 },
                new() { LicenseId = 2, LicenseNumber = "LIC-002", ProviderId = 2 }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(licenses);

            // Act
            var result = await _licenseService.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetByIdAsync Tests

        [Fact]
        public async Task GetByIdAsync_ShouldReturnLicense_WhenLicenseExists()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-001", ProviderId = 1 };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(license);

            // Act
            var result = await _licenseService.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result?.LicenseId.Should().Be(1);
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenLicenseDoesNotExist()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((License?)null);

            // Act
            var result = await _licenseService.GetByIdAsync(99);

            // Assert
            result.Should().BeNull();
        }

        #endregion

        #region GetByProviderIdAsync Tests

        [Fact]
        public async Task GetByProviderIdAsync_ShouldReturnLicensesForProvider()
        {
            // Arrange
            var licenses = new List<License>
            {
                new() { LicenseId = 1, LicenseNumber = "LIC-001", ProviderId = 1 },
                new() { LicenseId = 2, LicenseNumber = "LIC-002", ProviderId = 1 }
            };
            _mockRepository.Setup(r => r.GetByProviderIdAsync(1)).ReturnsAsync(licenses);

            // Act
            var result = await _licenseService.GetByProviderIdAsync(1);

            // Assert
            result.Should().HaveCount(2);
            result.All(l => l.ProviderId == 1).Should().BeTrue();
        }

        #endregion

        #region GetExpiredLicensesAsync Tests

        [Fact]
        public async Task GetExpiredLicensesAsync_ShouldReturnOnlyExpiredLicenses()
        {
            // Arrange
            var expiredLicenses = new List<License>
            {
                new() { LicenseId = 1, LicenseNumber = "LIC-001", ExpirationDate = DateTime.UtcNow.AddDays(-1), LicenseStatus = "Expired" }
            };
            _mockRepository.Setup(r => r.GetExpiredLicensesAsync()).ReturnsAsync(expiredLicenses);

            // Act
            var result = await _licenseService.GetExpiredLicensesAsync();

            // Assert
            result.Should().HaveCount(1);
            result.First().LicenseStatus.Should().Be("Expired");
        }

        #endregion

        #region CreateAsync Tests

        [Fact]
        public async Task CreateAsync_ShouldCreateLicense_WithValidData()
        {
            // Arrange
            var license = new License
            {
                LicenseNumber = "LIC-003",
                ProviderId = 1,
                ExpirationDate = DateTime.UtcNow.AddYears(1),
                LicenseStatus = "Active"
            };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<License>())).ReturnsAsync(license);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _licenseService.CreateAsync(license);

            // Assert
            result.Should().NotBeNull();
            result.CreatedDate.Should().NotBe(default);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<License>()), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenLicenseNumberIsEmpty()
        {
            // Arrange
            var license = new License
            {
                LicenseNumber = "",
                ProviderId = 1,
                ExpirationDate = DateTime.UtcNow.AddYears(1)
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _licenseService.CreateAsync(license));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenProviderIdIsInvalid()
        {
            // Arrange
            var license = new License
            {
                LicenseNumber = "LIC-003",
                ProviderId = 0,
                ExpirationDate = DateTime.UtcNow.AddYears(1)
            };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _licenseService.CreateAsync(license));
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_ShouldUpdateLicense()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-UPDATED", ProviderId = 1 };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(license);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<License>())).ReturnsAsync(license);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _licenseService.UpdateAsync(license);

            // Assert
            result.Should().NotBeNull();
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<License>()), Times.Once);
        }

        #endregion
    }
}
