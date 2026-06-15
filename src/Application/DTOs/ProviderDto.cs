namespace SusheelaAssessment.Application.DTOs;

/// <summary>
/// DTO for reading provider data
/// </summary>
public class ProviderDto
{
    public int ProviderId { get; set; }
    public string ProviderName { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedDate { get; set; }
    public int LicenseCount { get; set; }
}
