using Xunit;
using Moq;
using FluentAssertions;
using ProviderAssignmentStarter.Data.Repositories;
using ProviderAssignmentStarter.Models;
using ProviderAssignmentStarter.Services;

namespace ProviderAssignmentStarter.Tests.Unit.Services
{
    public class ProviderServiceTests
    {
        private readonly Mock<IProviderRepository> _mockRepository;
        private readonly ProviderService _providerService;

        public ProviderServiceTests()
        {
            _mockRepository = new Mock<IProviderRepository>();
            _providerService = new ProviderService(_mockRepository.Object);
        }

        #region GetAllAsync Tests

        [Fact]
        public async Task GetAllAsync_ShouldReturnAllProviders()
        {
            // Arrange
            var providers = new List<Provider>
            {
                new() { ProviderId = 1, ProviderName = "Provider 1", County = "County 1", Status = "Active" },
                new() { ProviderId = 2, ProviderName = "Provider 2", County = "County 2", Status = "Active" }
            };
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(providers);

            // Act
            var result = await _providerService.GetAllAsync();

            // Assert
            result.Should().HaveCount(2);
            result.Should().ContainEquivalentOf(providers[0]);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllAsync_ShouldReturnEmptyList_WhenNoProvidersExist()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Provider>());

            // Act
            var result = await _providerService.GetAllAsync();

            // Assert
            result.Should().BeEmpty();
        }

        #endregion

        #region GetAllActiveAsync Tests

        [Fact]
        public async Task GetAllActiveAsync_ShouldReturnOnlyActiveProviders()
        {
            // Arrange
            var activeProviders = new List<Provider>
            {
                new() { ProviderId = 1, ProviderName = "Active Provider", County = "County 1", Status = "Active" }
            };
            _mockRepository.Setup(r => r.GetAllActiveAsync()).ReturnsAsync(activeProviders);

            // Act
            var result = await _providerService.GetAllActiveAsync();

            // Assert
            result.Should().HaveCount(1);
            result.First().Status.Should().Be("Active");
        }

        #endregion

        #region GetByIdAsync Tests

        [Fact]
        public async Task GetByIdAsync_ShouldReturnProvider_WhenProviderExists()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Test Provider", County = "Test County" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(provider);

            // Act
            var result = await _providerService.GetByIdAsync(1);

            // Assert
            result.Should().NotBeNull();
            result?.ProviderId.Should().Be(1);
            result?.ProviderName.Should().Be("Test Provider");
        }

        [Fact]
        public async Task GetByIdAsync_ShouldReturnNull_WhenProviderDoesNotExist()
        {
            // Arrange
            _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((Provider?)null);

            // Act
            var result = await _providerService.GetByIdAsync(99);

            // Assert
            result.Should().BeNull();
        }

        #endregion

        #region GetByIdWithLicensesAsync Tests

        [Fact]
        public async Task GetByIdWithLicensesAsync_ShouldReturnProviderWithLicenses()
        {
            // Arrange
            var provider = new Provider
            {
                ProviderId = 1,
                ProviderName = "Test Provider",
                County = "Test County",
                Licenses = new List<License>
                {
                    new() { LicenseId = 1, LicenseNumber = "LIC-001" }
                }
            };
            _mockRepository.Setup(r => r.GetByIdWithLicensesAsync(1)).ReturnsAsync(provider);

            // Act
            var result = await _providerService.GetByIdWithLicensesAsync(1);

            // Assert
            result.Should().NotBeNull();
            result?.Licenses.Should().HaveCount(1);
        }

        #endregion

        #region CreateAsync Tests

        [Fact]
        public async Task CreateAsync_ShouldCreateProvider_WithValidData()
        {
            // Arrange
            var provider = new Provider { ProviderName = "New Provider", County = "New County" };
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Provider>())).ReturnsAsync(provider);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _providerService.CreateAsync(provider);

            // Assert
            result.Should().NotBeNull();
            result.CreatedDate.Should().NotBe(default);
            result.ModifiedDate.Should().NotBe(default);
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Provider>()), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenProviderNameIsEmpty()
        {
            // Arrange
            var provider = new Provider { ProviderName = "", County = "County" };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _providerService.CreateAsync(provider));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenProviderNameIsNull()
        {
            // Arrange
            var provider = new Provider { ProviderName = null!, County = "County" };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _providerService.CreateAsync(provider));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenCountyIsEmpty()
        {
            // Arrange
            var provider = new Provider { ProviderName = "Provider", County = "" };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _providerService.CreateAsync(provider));
        }

        [Fact]
        public async Task CreateAsync_ShouldThrowException_WhenCountyIsNull()
        {
            // Arrange
            var provider = new Provider { ProviderName = "Provider", County = null! };

            // Act & Assert
            await Assert.ThrowsAsync<ArgumentException>(() => _providerService.CreateAsync(provider));
        }

        #endregion

        #region UpdateAsync Tests

        [Fact]
        public async Task UpdateAsync_ShouldUpdateProvider()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Updated Provider", County = "Updated County" };
            _mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(provider);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Provider>())).ReturnsAsync(provider);
            _mockRepository.Setup(r => r.SaveAsync()).Returns(Task.CompletedTask);

            // Act
            var result = await _providerService.UpdateAsync(provider);

            // Assert
            result.Should().NotBeNull();
            result.ModifiedDate.Should().NotBe(default);
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<Provider>()), Times.Once);
            _mockRepository.Verify(r => r.SaveAsync(), Times.Once);
        }

        #endregion

        #region SearchByNameAsync Tests

        [Fact]
        public async Task SearchByNameAsync_ShouldReturnMatchingProviders()
        {
            // Arrange
            var searchResults = new List<Provider>
            {
                new() { ProviderId = 1, ProviderName = "ABC Healthcare", County = "County 1" }
            };
            _mockRepository.Setup(r => r.SearchByNameAsync("ABC")).ReturnsAsync(searchResults);

            // Act
            var result = await _providerService.SearchByNameAsync("ABC");

            // Assert
            result.Should().HaveCount(1);
            result.First().ProviderName.Should().Contain("ABC");
        }

        [Fact]
        public async Task SearchByNameAsync_ShouldReturnEmptyList_WhenNoMatch()
        {
            // Arrange
            _mockRepository.Setup(r => r.SearchByNameAsync("XYZ")).ReturnsAsync(new List<Provider>());

            // Act
            var result = await _providerService.SearchByNameAsync("XYZ");

            // Assert
            result.Should().BeEmpty();
        }

        #endregion
    }
}
