// Comprehensive tests for Provider entity
using SusheelaAssessment.Domain.Entities;

namespace SusheelaAssessment.Tests.Domain;

public class ProviderEntityTests
{
    [Fact]
    public void Provider_ShouldHaveDefaultValues()
    {
        // Arrange & Act
        var provider = new SusheelaAssessment.Domain.Entities.Provider();

        // Assert
        Assert.False(provider.IsDeleted);
        Assert.Equal("Pending", provider.Status);
        Assert.Empty(provider.Licenses);
    }

    [Fact]
    public void Provider_ShouldSetProperties()
    {
        // Arrange
        var provider = new Provider();

        // Act
        provider.ProviderId = 1;
        provider.ProviderName = "Test Clinic";
        provider.County = "Test County";
        provider.Status = "Active";

        // Assert
        Assert.Equal(1, provider.ProviderId);
        Assert.Equal("Test Clinic", provider.ProviderName);
        Assert.Equal("Test County", provider.County);
        Assert.Equal("Active", provider.Status);
    }

    [Fact]
    public void Provider_ShouldHaveLicenseCollection()
    {
        // Arrange & Act
        var provider = new Provider();

        // Assert
        Assert.NotNull(provider.Licenses);
        Assert.IsAssignableFrom<ICollection<License>>(provider.Licenses);
    }

    [Fact]
    public void Provider_ShouldAddLicenses()
    {
        // Arrange
        var provider = new Provider();
        var license = new License { LicenseId = 1, LicenseNumber = "LIC001" };

        // Act
        provider.Licenses.Add(license);

        // Assert
        Assert.Single(provider.Licenses);
        Assert.Contains(license, provider.Licenses);
    }

    [Fact]
    public void Provider_ShouldSoftDelete()
    {
        // Arrange
        var provider = new Provider { ProviderId = 1, ProviderName = "Test" };

        // Act
        provider.IsDeleted = true;
        provider.DeletedDate = DateTime.UtcNow;

        // Assert
        Assert.True(provider.IsDeleted);
        Assert.NotNull(provider.DeletedDate);
    }

    [Fact]
    public void Provider_ShouldTrackCreatedDate()
    {
        // Arrange & Act
        var provider = new Provider { ProviderName = "Test" };

        // Assert
        Assert.NotEqual(default(DateTime), provider.CreatedDate);
    }

    [Fact]
    public void BaseEntity_ShouldInitializeWithDefaults()
    {
        // Arrange & Act
        var provider = new Provider();

        // Assert
        Assert.False(provider.IsDeleted);
        Assert.Null(provider.DeletedDate);
        Assert.NotEqual(default(DateTime), provider.CreatedDate);
    }
}
