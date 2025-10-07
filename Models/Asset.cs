using System.ComponentModel.DataAnnotations;

namespace AssetManagementApp.Models
{
    /// <summary>
    /// Represents an asset in the asset management system.
    /// Implements IValidatableObject for custom validation logic including
    /// intelligent date validation and business rule enforcement.
    /// Features automatic status management based on warranty expiry.
    /// </summary>
    public class Asset : IValidatableObject
    {
        /// <summary>
        /// Gets or sets the unique identifier for the asset.
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Gets or sets the name of the asset.
        /// Required field with maximum length of 100 characters.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string AssetName { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the type/category of the asset (e.g., Laptop, Desktop, Monitor).
        /// Required field with maximum length of 50 characters.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string AssetType { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the make and model of the asset.
        /// Optional field with maximum length of 100 characters.
        /// </summary>
        [StringLength(100)]
        public string MakeModel { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the serial number of the asset.
        /// Required field with maximum length of 100 characters.
        /// Must be unique across all assets in the system.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string SerialNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the date when the asset was purchased.
        /// Cannot be set to a future date (validated by custom validation).
        /// </summary>
        public DateTime PurchaseDate { get; set; }
        
        /// <summary>
        /// Gets or sets the warranty expiry date of the asset.
        /// Optional field. Cannot be before the purchase date (validated by custom validation).
        /// Used for automatic status management.
        /// </summary>
        public DateTime? WarrantyExpiryDate { get; set; }
        
        /// <summary>
        /// Gets or sets the physical condition of the asset.
        /// Defaults to New condition.
        /// </summary>
        public AssetCondition Condition { get; set; } = AssetCondition.New;
        
        /// <summary>
        /// Gets or sets the current status of the asset.
        /// Automatically managed based on warranty expiry and assignments.
        /// Defaults to Available status.
        /// </summary>
        public AssetStatus Status { get; set; } = AssetStatus.Available;
        
        /// <summary>
        /// Gets or sets a value indicating whether this asset is designated as a spare.
        /// Spare assets are backup items kept in inventory.
        /// Defaults to false.
        /// </summary>
        public bool IsSpare { get; set; } = false;
        
        /// <summary>
        /// Gets or sets detailed specifications of the asset.
        /// Optional field with maximum length of 1000 characters.
        /// Can include technical details, configuration, etc.
        /// </summary>
        [StringLength(1000)]
        public string Specifications { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the date when the asset record was created.
        /// Automatically set to current UTC time when the asset is created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Gets or sets the collection of asset assignments for this asset.
        /// Navigation property for Entity Framework relationships.
        /// Tracks the complete assignment history of the asset.
        /// </summary>
        public virtual ICollection<AssetAssignment> AssetAssignments { get; set; } = new List<AssetAssignment>();
        
        /// <summary>
        /// Performs custom validation on the asset model.
        /// Implements intelligent business rule validation including:
        /// - Warranty expiry date cannot be before purchase date
        /// - Purchase date cannot be in the future
        /// </summary>
        /// <param name="validationContext">The validation context</param>
        /// <returns>A collection of validation results</returns>
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            var results = new List<ValidationResult>();
            
            // Validate warranty expiry date is not before purchase date
            if (WarrantyExpiryDate.HasValue && WarrantyExpiryDate.Value.Date < PurchaseDate.Date)
            {
                results.Add(new ValidationResult(
                    "Warranty expiry date cannot be before the purchase date.",
                    new[] { nameof(WarrantyExpiryDate) }));
            }
            
            // Validate purchase date is not in the future
            if (PurchaseDate.Date > DateTime.Now.Date)
            {
                results.Add(new ValidationResult(
                    "Purchase date cannot be in the future.",
                    new[] { nameof(PurchaseDate) }));
            }
            
            return results;
        }
        
        /// <summary>
        /// Gets a value indicating whether the asset's warranty has expired.
        /// Returns true if the warranty expiry date is in the past.
        /// Used for automatic status management.
        /// </summary>
        public bool IsExpired => WarrantyExpiryDate.HasValue && WarrantyExpiryDate.Value.Date < DateTime.Now.Date;
        
        /// <summary>
        /// Gets a value indicating whether the asset's warranty is expiring soon (within 30 days).
        /// Used for generating warranty expiry alerts and reports.
        /// </summary>
        public bool IsExpiringSoon => WarrantyExpiryDate.HasValue && 
            WarrantyExpiryDate.Value.Date >= DateTime.Now.Date && 
            WarrantyExpiryDate.Value.Date <= DateTime.Now.Date.AddDays(30);
    }
    
    /// <summary>
    /// Represents the physical condition of an asset.
    /// Used to track the physical state and maintenance needs.
    /// </summary>
    public enum AssetCondition
    {
        /// <summary>Brand new asset in perfect condition</summary>
        New,
        /// <summary>Asset in good working condition</summary>
        Good,
        /// <summary>Asset needs repair or maintenance</summary>
        NeedsRepair,
        /// <summary>Asset is damaged and may not be functional</summary>
        Damaged
    }
    
    /// <summary>
    /// Represents the operational status of an asset.
    /// Determines asset availability and lifecycle state.
    /// Some statuses are automatically managed by the system.
    /// </summary>
    public enum AssetStatus
    {
        /// <summary>Asset is available for assignment</summary>
        Available,
        /// <summary>Asset is currently assigned to an employee</summary>
        Assigned,
        /// <summary>Asset is under repair or maintenance</summary>
        UnderRepair,
        /// <summary>Asset is permanently retired from service</summary>
        Retired,
        /// <summary>Asset warranty has expired (automatically set by system)</summary>
        Expired
    }
}

