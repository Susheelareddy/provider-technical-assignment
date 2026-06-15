namespace ProviderAssignmentStarter.Models
{
    public class License
    {
        public int LicenseId { get; set; }
        
        public int ProviderId { get; set; }
        
        public string LicenseNumber { get; set; } = string.Empty;
        
        public string LicenseStatus { get; set; } = "Active"; // Active, Expired, Suspended
        
        public DateTime ExpirationDate { get; set; }
        
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        public DateTime ModifiedDate { get; set; } = DateTime.UtcNow;
        
        // Soft Delete Fields
        public bool IsDeleted { get; set; } = false;
        
        public DateTime? DeletedDate { get; set; }
        
        // Navigation Property
        public Provider? Provider { get; set; }
    }
}
