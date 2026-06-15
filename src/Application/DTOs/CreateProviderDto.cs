namespace SusheelaAssessment.Application.DTOs;

/// <summary>
/// DTO for creating a new provider
/// </summary>
public class CreateProviderDto
{
    public string ProviderName { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
}
