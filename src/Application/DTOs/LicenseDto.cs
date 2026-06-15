namespace SusheelaAssessment.Application.DTOs;

/// <summary>
/// DTO for reading license data
/// </summary>
public class LicenseDto
{
    public int LicenseId { get; set; }
    public int ProviderId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseStatus { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
    public DateTime CreatedDate { get; set; }
    public string ProviderName { get; set; } = string.Empty;
}
