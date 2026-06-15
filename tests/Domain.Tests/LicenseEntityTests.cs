// Comprehensive tests for License entity
using SusheelaAssessment.Domain.Entities;

namespace SusheelaAssessment.Tests.Domain;

public class LicenseEntityTests
{
    [Fact]
    public void License_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var license = new License();

        // Assert
        Assert.False(license.IsDeleted);
        Assert.NotEqual(default(DateTime), license.CreatedDate);
    }

    [Fact]
    public void License_ShouldSetProperties()
    {
        // Arrange
        var license = new License();
        var expirationDate = DateTime.UtcNow.AddYears(1);

        // Act
        license.LicenseId = 1;
        license.ProviderId = 1;
        license.LicenseNumber = "LIC001";
        license.LicenseStatus = "Active";
        license.ExpirationDate = expirationDate;

        // Assert
        Assert.Equal(1, license.LicenseId);
        Assert.Equal(1, license.ProviderId);
        Assert.Equal("LIC001", license.LicenseNumber);
        Assert.Equal("Active", license.LicenseStatus);
        Assert.Equal(expirationDate, license.ExpirationDate);
    }

    [Fact]
    public void License_ShouldHaveProviderNavigation()
    {
        // Arrange
        var provider = new Provider { ProviderId = 1, ProviderName = "Test Clinic" };
        var license = new License { LicenseId = 1, ProviderId = 1 };

        // Act
        license.Provider = provider;

        // Assert
        Assert.NotNull(license.Provider);
        Assert.Equal("Test Clinic", license.Provider.ProviderName);
    }

    [Fact]
    public void License_ShouldSoftDelete()
    {
        // Arrange
        var license = new License { LicenseId = 1, LicenseNumber = "LIC001" };

        // Act
        license.IsDeleted = true;
        license.DeletedDate = DateTime.UtcNow;

        // Assert
        Assert.True(license.IsDeleted);
        Assert.NotNull(license.DeletedDate);
    }

    [Fact]
    public void License_ShouldTrackCreatedDate()
    {
        // Arrange & Act
        var license = new License { LicenseNumber = "LIC001" };

        // Assert
        Assert.NotEqual(default(DateTime), license.CreatedDate);
    }

    [Fact]
    public void License_WithVariousStatuses_ShouldSetCorrectly()
    {
        // Arrange
        var statuses = new[] { "Active", "Expired", "Suspended", "Pending" };

        // Act & Assert
        foreach (var status in statuses)
        {
            var license = new License { LicenseStatus = status };
            Assert.Equal(status, license.LicenseStatus);
        }
    }

    [Fact]
    public void License_ShouldAllowFutureExpirationDates()
    {
        // Arrange
        var license = new License();
        var futureDate = DateTime.UtcNow.AddYears(2);

        // Act
        license.ExpirationDate = futureDate;

        // Assert
        Assert.Equal(futureDate, license.ExpirationDate);
    }

    [Fact]
    public void License_ShouldAllowPastExpirationDates()
    {
        // Arrange
        var license = new License();
        var pastDate = DateTime.UtcNow.AddMonths(-1);

        // Act
        license.ExpirationDate = pastDate;

        // Assert
        Assert.Equal(pastDate, license.ExpirationDate);
    }
}
