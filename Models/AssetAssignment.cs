using System.ComponentModel.DataAnnotations;

namespace AssetManagementApp.Models
{
    /// <summary>
    /// Represents an assignment of an asset to an employee.
    /// Tracks the complete lifecycle of asset assignments including assignment and return dates.
    /// Maintains relationships between assets and employees with audit trail capabilities.
    /// </summary>
    public class AssetAssignment
    {
        /// <summary>
        /// Gets or sets the unique identifier for the assignment.
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Gets or sets the ID of the assigned asset.
        /// Foreign key reference to the Asset entity.
        /// </summary>
        public int AssetId { get; set; }
        
        /// <summary>
        /// Gets or sets the assigned asset.
        /// Navigation property for Entity Framework relationships.
        /// </summary>
        public virtual Asset Asset { get; set; } = null!;
        
        /// <summary>
        /// Gets or sets the ID of the employee receiving the asset.
        /// Foreign key reference to the Employee entity.
        /// </summary>
        public int EmployeeId { get; set; }
        
        /// <summary>
        /// Gets or sets the employee receiving the asset.
        /// Navigation property for Entity Framework relationships.
        /// </summary>
        public virtual Employee Employee { get; set; } = null!;
        
        /// <summary>
        /// Gets or sets the date when the asset was assigned.
        /// Automatically set to current UTC time when the assignment is created.
        /// </summary>
        public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Gets or sets the date when the asset was returned.
        /// Null indicates the asset is still assigned and has not been returned.
        /// </summary>
        public DateTime? ReturnedDate { get; set; }
        
        /// <summary>
        /// Gets or sets notes about the assignment.
        /// Optional field for additional information about the assignment or return.
        /// Maximum length of 500 characters.
        /// </summary>
        [StringLength(500)]
        public string Notes { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets a value indicating whether the assignment is currently active.
        /// True means the asset is still assigned, false means it has been returned.
        /// Used for filtering active assignments and maintaining assignment history.
        /// </summary>
        public bool IsActive { get; set; } = true;
    }
}

