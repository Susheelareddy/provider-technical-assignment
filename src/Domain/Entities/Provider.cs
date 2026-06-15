namespace SusheelaAssessment.Domain.Entities;

/// <summary>
/// Provider entity representing healthcare/service providers
/// </summary>
public class Provider : BaseEntity
{
    public int ProviderId { get; set; }
    
    public string ProviderName { get; set; } = string.Empty;
    
    public string County { get; set; } = string.Empty;
    
    /// <summary>
    /// Status: Active, Inactive, Pending
    /// </summary>
    public string Status { get; set; } = "Pending";
    
    // Navigation property
    public ICollection<License> Licenses { get; set; } = new List<License>();
}
