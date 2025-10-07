using System.ComponentModel.DataAnnotations;

namespace AssetManagementApp.Models
{
    /// <summary>
    /// Represents an employee in the asset management system.
    /// Contains personal information, contact details, and organizational data.
    /// Tracks employee status and maintains relationships with asset assignments.
    /// </summary>
    public class Employee
    {
        /// <summary>
        /// Gets or sets the unique identifier for the employee.
        /// </summary>
        public int Id { get; set; }
        
        /// <summary>
        /// Gets or sets the full name of the employee.
        /// Required field with maximum length of 100 characters.
        /// </summary>
        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the department where the employee works.
        /// Required field with maximum length of 50 characters.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Department { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the employee's email address.
        /// Required field with email validation and maximum length of 100 characters.
        /// </summary>
        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the employee's phone number.
        /// Optional field with phone number validation and maximum length of 20 characters.
        /// </summary>
        [Phone]
        [StringLength(20)]
        public string PhoneNumber { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the employee's job designation or title.
        /// Required field with maximum length of 50 characters.
        /// </summary>
        [Required]
        [StringLength(50)]
        public string Designation { get; set; } = string.Empty;
        
        /// <summary>
        /// Gets or sets the current status of the employee.
        /// Determines if the employee can be assigned assets.
        /// Defaults to Active status.
        /// </summary>
        public EmployeeStatus Status { get; set; } = EmployeeStatus.Active;
        
        /// <summary>
        /// Gets or sets the date when the employee record was created.
        /// Automatically set to current UTC time when the employee is created.
        /// </summary>
        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;
        
        /// <summary>
        /// Gets or sets the collection of asset assignments for this employee.
        /// Navigation property for Entity Framework relationships.
        /// Tracks all assets currently and previously assigned to the employee.
        /// </summary>
        public virtual ICollection<AssetAssignment> AssetAssignments { get; set; } = new List<AssetAssignment>();
    }
    
    /// <summary>
    /// Represents the status of an employee in the system.
    /// Determines employee availability for asset assignments.
    /// </summary>
    public enum EmployeeStatus
    {
        /// <summary>Employee is active and can be assigned assets</summary>
        Active,
        /// <summary>Employee is inactive and cannot be assigned new assets</summary>
        Inactive
    }
}

