namespace SusheelaAssessment.Domain.Entities;

/// <summary>
/// Base entity class with common audit fields
/// </summary>
public abstract class BaseEntity
{
    public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; } = false;
    public DateTime? DeletedDate { get; set; }
}
