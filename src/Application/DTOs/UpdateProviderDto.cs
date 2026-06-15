namespace SusheelaAssessment.Application.DTOs;

/// <summary>
/// DTO for updating a provider
/// </summary>
public class UpdateProviderDto
{
    public string ProviderName { get; set; } = string.Empty;
    public string County { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}
