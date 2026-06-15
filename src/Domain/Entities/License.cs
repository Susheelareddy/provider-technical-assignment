namespace SusheelaAssessment.Domain.Entities;

/// <summary>
/// License entity representing provider licenses
/// </summary>
public class License : BaseEntity
{
    public int LicenseId { get; set; }
    
    public int ProviderId { get; set; }
    
    public string LicenseNumber { get; set; } = string.Empty;
    
    /// <summary>
    /// Status: Active, Expired, Suspended
    /// </summary>
    public string LicenseStatus { get; set; } = "Active";
    
    public DateTime ExpirationDate { get; set; }
    
    // Navigation property
    public Provider? Provider { get; set; }
}
