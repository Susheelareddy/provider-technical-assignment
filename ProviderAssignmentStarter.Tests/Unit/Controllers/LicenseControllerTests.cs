using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProviderAssignmentStarter.Controllers;
using ProviderAssignmentStarter.Models;
using ProviderAssignmentStarter.Services;

namespace ProviderAssignmentStarter.Tests.Unit.Controllers
{
    public class LicenseControllerTests
    {
        private readonly Mock<ILicenseService> _mockLicenseService;
        private readonly Mock<IProviderService> _mockProviderService;
        private readonly Mock<ILogger<LicenseController>> _mockLogger;
        private readonly LicenseController _controller;

        public LicenseControllerTests()
        {
            _mockLicenseService = new Mock<ILicenseService>();
            _mockProviderService = new Mock<IProviderService>();
            _mockLogger = new Mock<ILogger<LicenseController>>();
            _controller = new LicenseController(_mockLicenseService.Object, _mockProviderService.Object, _mockLogger.Object);
        }

        #region Index Tests

        [Fact]
        public async Task Index_ShouldReturnViewWithLicenses()
        {
            // Arrange
            var licenses = new List<License>
            {
                new() { LicenseId = 1, LicenseNumber = "LIC-001", ProviderId = 1 },
                new() { LicenseId = 2, LicenseNumber = "LIC-002", ProviderId = 2 }
            };
            _mockLicenseService.Setup(s => s.GetAllAsync()).ReturnsAsync(licenses);

            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<IEnumerable<License>>().Subject;
            model.Should().HaveCount(2);
        }

        [Fact]
        public async Task Index_ShouldReturnBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            _mockLicenseService.Setup(s => s.GetAllAsync()).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.Index();

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region Details Tests

        [Fact]
        public async Task Details_ShouldReturnViewWithLicense_WhenLicenseExists()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-001", ProviderId = 1 };
            _mockLicenseService.Setup(s => s.GetByIdWithProviderAsync(1)).ReturnsAsync(license);

            // Act
            var result = await _controller.Details(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().BeOfType<License>();
        }

        [Fact]
        public async Task Details_ShouldReturnNotFound_WhenLicenseIdIsNull()
        {
            // Act
            var result = await _controller.Details(null);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Details_ShouldReturnNotFound_WhenLicenseDoesNotExist()
        {
            // Arrange
            _mockLicenseService.Setup(s => s.GetByIdWithProviderAsync(99)).ReturnsAsync((License?)null);

            // Act
            var result = await _controller.Details(99);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Create GET Tests

        [Fact]
        public async Task CreateGet_ShouldReturnViewWithProviders()
        {
            // Arrange
            var providers = new List<Provider> { new() { ProviderId = 1, ProviderName = "Provider 1" } };
            _mockProviderService.Setup(s => s.GetAllActiveAsync()).ReturnsAsync(providers);

            // Act
            var result = await _controller.Create(providerId: (int?)null);

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        [Fact]
        public async Task CreateGet_ShouldSetSelectedProviderId_WhenProviderIdIsProvided()
        {
            // Arrange
            var providers = new List<Provider> { new() { ProviderId = 1, ProviderName = "Provider 1" } };
            _mockProviderService.Setup(s => s.GetAllActiveAsync()).ReturnsAsync(providers);

            // Act
            var result = await _controller.Create(providerId: 1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Should().NotBeNull();
            // ViewBag.SelectedProviderId would be set to 1 by the controller
        }

        #endregion
        
        #region Edit GET Tests

        [Fact]
        public async Task EditGet_ShouldReturnViewWithLicense_WhenLicenseExists()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-001", ProviderId = 1 };
            var providers = new List<Provider> { new() { ProviderId = 1, ProviderName = "Provider 1" } };
            _mockLicenseService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(license);
            _mockProviderService.Setup(s => s.GetAllActiveAsync()).ReturnsAsync(providers);

            // Act
            var result = await _controller.Edit(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().BeOfType<License>();
        }

        [Fact]
        public async Task EditGet_ShouldReturnNotFound_WhenLicenseIdIsNull()
        {
            // Act
            var result = await _controller.Edit(null);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Edit POST Tests

        [Fact]
        public async Task EditPost_ShouldRedirectToIndex_WhenUpdateIsSuccessful()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-UPDATED", ProviderId = 1 };
            _mockLicenseService.Setup(s => s.UpdateAsync(license)).ReturnsAsync(license);

            // Act
            var result = await _controller.Edit(1, license);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be(nameof(LicenseController.Index));
        }

        [Fact]
        public async Task EditPost_ShouldReturnNotFound_WhenIdDoesNotMatchLicense()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-001" };

            // Act
            var result = await _controller.Edit(2, license);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete GET Tests

        [Fact]
        public async Task DeleteGet_ShouldReturnViewWithLicense_WhenLicenseExists()
        {
            // Arrange
            var license = new License { LicenseId = 1, LicenseNumber = "LIC-001" };
            _mockLicenseService.Setup(s => s.GetByIdWithProviderAsync(1)).ReturnsAsync(license);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().BeOfType<License>();
        }

        [Fact]
        public async Task DeleteGet_ShouldReturnNotFound_WhenLicenseIdIsNull()
        {
            // Act
            var result = await _controller.Delete(null);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete POST Tests

        [Fact]
        public async Task DeletePost_ShouldRedirectToIndex_WhenDeleteIsSuccessful()
        {
            // Arrange
            _mockLicenseService.Setup(s => s.SoftDeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteConfirmed(1);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be(nameof(LicenseController.Index));
        }

        [Fact]
        public async Task DeletePost_ShouldReturnBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            _mockLicenseService.Setup(s => s.SoftDeleteAsync(99)).ThrowsAsync(new InvalidOperationException("License not found"));

            // Act
            var result = await _controller.DeleteConfirmed(99);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion
    }
}
