using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Data;
using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Service class for managing asset assignment operations.
    /// Handles the complete lifecycle of asset assignments including creation, updates, and returns.
    /// Implements business rules for asset availability and assignment tracking.
    /// </summary>
    public class AssetAssignmentService : IAssetAssignmentService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the AssetAssignmentService class.
        /// </summary>
        /// <param name="context">The database context for assignment operations</param>
        public AssetAssignmentService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all asset assignments with related asset and employee data.
        /// Orders assignments by most recent assignment date first.
        /// </summary>
        /// <returns>A collection of all asset assignments with navigation properties loaded</returns>
        public async Task<IEnumerable<AssetAssignment>> GetAllAssignmentsAsync()
        {
            return await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific asset assignment by ID with related data.
        /// </summary>
        /// <param name="id">The unique identifier of the assignment</param>
        /// <returns>The assignment with the specified ID, or null if not found</returns>
        public async Task<AssetAssignment?> GetAssignmentByIdAsync(int id)
        {
            return await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .FirstOrDefaultAsync(aa => aa.Id == id);
        }

        /// <summary>
        /// Assigns an asset to an employee, creating a new assignment record.
        /// Validates that both the asset is available and the employee is active.
        /// Automatically updates the asset status to "Assigned".
        /// </summary>
        /// <param name="assetId">The ID of the asset to assign</param>
        /// <param name="employeeId">The ID of the employee receiving the asset</param>
        /// <param name="notes">Optional notes about the assignment</param>
        /// <returns>The created assignment record</returns>
        /// <exception cref="InvalidOperationException">Thrown when asset is not available or employee is not active</exception>
        public async Task<AssetAssignment> AssignAssetAsync(int assetId, int employeeId, string notes = "")
        {
            // Check if asset is available
            var asset = await _context.Assets.FindAsync(assetId);
            if (asset == null || asset.Status != AssetStatus.Available)
            {
                throw new InvalidOperationException("Asset is not available for assignment.");
            }

            // Check if employee exists and is active
            var employee = await _context.Employees.FindAsync(employeeId);
            if (employee == null || employee.Status != EmployeeStatus.Active)
            {
                throw new InvalidOperationException("Employee is not available for asset assignment.");
            }

            // Create assignment
            var assignment = new AssetAssignment
            {
                AssetId = assetId,
                EmployeeId = employeeId,
                AssignedDate = DateTime.UtcNow,
                Notes = notes,
                IsActive = true
            };

            _context.AssetAssignments.Add(assignment);

            // Update asset status
            asset.Status = AssetStatus.Assigned;

            await _context.SaveChangesAsync();
            return assignment;
        }

        /// <summary>
        /// Processes the return of an assigned asset, marking the assignment as inactive.
        /// Updates the asset status back to "Available" and records the return date and notes.
        /// </summary>
        /// <param name="assignmentId">The ID of the assignment to return</param>
        /// <param name="notes">Optional notes about the return</param>
        /// <returns>True if the return was successful, false if assignment not found or already returned</returns>
        public async Task<bool> ReturnAssetAsync(int assignmentId, string notes = "")
        {
            var assignment = await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .FirstOrDefaultAsync(aa => aa.Id == assignmentId && aa.IsActive);

            if (assignment == null)
                return false;

            // Update assignment
            assignment.ReturnedDate = DateTime.UtcNow;
            assignment.IsActive = false;
            if (!string.IsNullOrWhiteSpace(notes))
            {
                assignment.Notes += $" | Returned: {notes}";
            }

            // Update asset status
            assignment.Asset.Status = AssetStatus.Available;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<AssetAssignment>> GetActiveAssignmentsAsync()
        {
            return await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .Where(aa => aa.IsActive)
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetAssignment>> GetAssignmentHistoryByAssetAsync(int assetId)
        {
            return await _context.AssetAssignments
                .Include(aa => aa.Employee)
                .Where(aa => aa.AssetId == assetId)
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();
        }

        public async Task<IEnumerable<AssetAssignment>> GetAssignmentHistoryByEmployeeAsync(int employeeId)
        {
            return await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Where(aa => aa.EmployeeId == employeeId)
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();
        }

        public async Task<AssetAssignment?> GetActiveAssignmentByAssetAsync(int assetId)
        {
            return await _context.AssetAssignments
                .Include(aa => aa.Employee)
                .FirstOrDefaultAsync(aa => aa.AssetId == assetId && aa.IsActive);
        }
    }
}

