namespace SusheelaAssessment.Application.DTOs;

/// <summary>
/// DTO for updating a license
/// </summary>
public class UpdateLicenseDto
{
    public string LicenseNumber { get; set; } = string.Empty;
    public string LicenseStatus { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
}
