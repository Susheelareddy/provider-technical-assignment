namespace ProviderAssignmentStarter.Models
{
    public class Provider
    {
        public int ProviderId { get; set; }
        
        public string ProviderName { get; set; } = string.Empty;
        
        public string County { get; set; } = string.Empty;
        
        public string Status { get; set; } = "Active"; // Active, Inactive, Pending
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        
        // Soft Delete Fields
        public bool IsDeleted { get; set; } = false;
        
        public DateTime? DeletedDate { get; set; }
        
        // Navigation Property
        public ICollection<License> Licenses { get; set; } = new List<License>();
    }
}
