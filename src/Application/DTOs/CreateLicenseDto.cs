namespace SusheelaAssessment.Application.DTOs;

/// <summary>
/// DTO for creating a new license
/// </summary>
public class CreateLicenseDto
{
    public int ProviderId { get; set; }
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseStatus { get; set; } = "Active";
    public DateTime ExpirationDate { get; set; }
}
