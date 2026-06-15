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
    public class ProviderControllerTests
    {
        private readonly Mock<IProviderService> _mockProviderService;
        private readonly Mock<ILogger<ProviderController>> _mockLogger;
        private readonly ProviderController _controller;

        public ProviderControllerTests()
        {
            _mockProviderService = new Mock<IProviderService>();
            _mockLogger = new Mock<ILogger<ProviderController>>();
            _controller = new ProviderController(_mockProviderService.Object, _mockLogger.Object);
        }

        #region Index Tests

        [Fact]
        public async Task Index_ShouldReturnViewWithProviders()
        {
            // Arrange
            var providers = new List<Provider>
            {
                new() { ProviderId = 1, ProviderName = "Provider 1", County = "County 1" },
                new() { ProviderId = 2, ProviderName = "Provider 2", County = "County 2" }
            };
            _mockProviderService.Setup(s => s.GetAllActiveAsync()).ReturnsAsync(providers);

            // Act
            var result = await _controller.Index();

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeAssignableTo<IEnumerable<Provider>>().Subject;
            model.Should().HaveCount(2);
        }

        [Fact]
        public async Task Index_ShouldReturnBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            _mockProviderService.Setup(s => s.GetAllActiveAsync()).ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.Index();

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion

        #region Details Tests

        [Fact]
        public async Task Details_ShouldReturnViewWithProvider_WhenProviderExists()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Test Provider", County = "Test County" };
            _mockProviderService.Setup(s => s.GetByIdWithLicensesAsync(1)).ReturnsAsync(provider);
            _mockProviderService.Setup(s => s.GetAllActiveAsync()).ReturnsAsync(new List<Provider>());

            // Act
            var result = await _controller.Details(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            var model = viewResult.Model.Should().BeOfType<Provider>().Subject;
            model.ProviderId.Should().Be(1);
        }

        [Fact]
        public async Task Details_ShouldReturnNotFound_WhenProviderIdIsNull()
        {
            // Act
            var result = await _controller.Details(null);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Details_ShouldReturnNotFound_WhenProviderDoesNotExist()
        {
            // Arrange
            _mockProviderService.Setup(s => s.GetByIdWithLicensesAsync(99)).ReturnsAsync((Provider?)null);

            // Act
            var result = await _controller.Details(99);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Create GET Tests

        [Fact]
        public void CreateGet_ShouldReturnView()
        {
            // Act
            var result = _controller.Create();

            // Assert
            result.Should().BeOfType<ViewResult>();
        }

        #endregion

        #region Create POST Tests

        [Fact]
        public async Task CreatePost_ShouldRedirectToIndex_WhenProviderIsCreatedSuccessfully()
        {
            // Arrange
            var provider = new Provider { ProviderName = "New Provider", County = "New County" };
            _mockProviderService.Setup(s => s.CreateAsync(provider)).ReturnsAsync(provider);

            // Act
            var result = await _controller.Create(provider);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be(nameof(ProviderController.Index));
        }

        [Fact]
        public async Task CreatePost_ShouldReturnViewWithErrors_WhenExceptionOccurs()
        {
            // Arrange
            var provider = new Provider { ProviderName = "", County = "County" };
            _mockProviderService.Setup(s => s.CreateAsync(provider)).ThrowsAsync(new ArgumentException("Provider name is required"));

            // Act
            var result = await _controller.Create(provider);

            // Assert
            result.Should().BeOfType<ViewResult>();
            _controller.ModelState.IsValid.Should().BeFalse();
        }

        #endregion

        #region Edit GET Tests

        [Fact]
        public async Task EditGet_ShouldReturnViewWithProvider_WhenProviderExists()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Test Provider" };
            _mockProviderService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(provider);

            // Act
            var result = await _controller.Edit(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().BeOfType<Provider>();
        }

        [Fact]
        public async Task EditGet_ShouldReturnNotFound_WhenProviderIdIsNull()
        {
            // Act
            var result = await _controller.Edit(null);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task EditGet_ShouldReturnNotFound_WhenProviderDoesNotExist()
        {
            // Arrange
            _mockProviderService.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((Provider?)null);

            // Act
            var result = await _controller.Edit(99);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Edit POST Tests

        [Fact]
        public async Task EditPost_ShouldRedirectToIndex_WhenUpdateIsSuccessful()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Updated Provider", County = "Updated County" };
            _mockProviderService.Setup(s => s.UpdateAsync(provider)).ReturnsAsync(provider);

            // Act
            var result = await _controller.Edit(1, provider);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be(nameof(ProviderController.Index));
        }

        [Fact]
        public async Task EditPost_ShouldReturnNotFound_WhenIdDoesNotMatchProvider()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Test" };

            // Act
            var result = await _controller.Edit(2, provider);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete GET Tests

        [Fact]
        public async Task DeleteGet_ShouldReturnViewWithProvider_WhenProviderExists()
        {
            // Arrange
            var provider = new Provider { ProviderId = 1, ProviderName = "Test Provider" };
            _mockProviderService.Setup(s => s.GetByIdAsync(1)).ReturnsAsync(provider);

            // Act
            var result = await _controller.Delete(1);

            // Assert
            var viewResult = result.Should().BeOfType<ViewResult>().Subject;
            viewResult.Model.Should().BeOfType<Provider>();
        }

        [Fact]
        public async Task DeleteGet_ShouldReturnNotFound_WhenProviderIdIsNull()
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
            _mockProviderService.Setup(s => s.SoftDeleteAsync(1)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.DeleteConfirmed(1);

            // Assert
            var redirectResult = result.Should().BeOfType<RedirectToActionResult>().Subject;
            redirectResult.ActionName.Should().Be(nameof(ProviderController.Index));
        }

        [Fact]
        public async Task DeletePost_ShouldReturnBadRequest_WhenExceptionOccurs()
        {
            // Arrange
            _mockProviderService.Setup(s => s.SoftDeleteAsync(99)).ThrowsAsync(new InvalidOperationException("Provider not found"));

            // Act
            var result = await _controller.DeleteConfirmed(99);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        #endregion
    }
}
