using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Data;
using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Service class for managing asset operations including CRUD operations,
    /// automatic status management, and business rule enforcement.
    /// Implements intelligent asset lifecycle management with warranty-based status updates.
    /// </summary>
    public class AssetService : IAssetService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the AssetService class.
        /// </summary>
        /// <param name="context">The database context for asset operations</param>
        public AssetService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all assets from the database ordered by name.
        /// Automatically updates asset statuses based on warranty expiry before returning.
        /// </summary>
        /// <returns>A collection of all assets with updated statuses</returns>
        public async Task<IEnumerable<Asset>> GetAllAssetsAsync()
        {
            var assets = await _context.Assets
                .OrderBy(a => a.AssetName)
                .ToListAsync();
                
            // Update status for all assets based on expiry
            await UpdateAllAssetStatusesAsync();
            
            return assets;
        }
        
        /// <summary>
        /// Updates the status of all assets based on their warranty expiry dates.
        /// Assets with expired warranties are automatically marked as "Expired".
        /// This method is called automatically when retrieving assets to ensure data consistency.
        /// </summary>
        /// <returns>A task representing the asynchronous operation</returns>
        public async Task UpdateAllAssetStatusesAsync()
        {
            var assets = await _context.Assets.ToListAsync();
            bool hasChanges = false;
            
            foreach (var asset in assets)
            {
                var originalStatus = asset.Status;
                UpdateAssetStatusBasedOnExpiry(asset);
                
                if (originalStatus != asset.Status)
                {
                    hasChanges = true;
                }
            }
            
            if (hasChanges)
            {
                await _context.SaveChangesAsync();
            }
        }

        /// <summary>
        /// Retrieves a specific asset by its ID, including related assignment data.
        /// </summary>
        /// <param name="id">The unique identifier of the asset</param>
        /// <returns>The asset with the specified ID, or null if not found</returns>
        public async Task<Asset?> GetAssetByIdAsync(int id)
        {
            return await _context.Assets
                .Include(a => a.AssetAssignments)
                .ThenInclude(aa => aa.Employee)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        /// <summary>
        /// Creates a new asset in the database.
        /// Automatically sets the appropriate status based on warranty expiry date.
        /// </summary>
        /// <param name="asset">The asset to create</param>
        /// <returns>The created asset with updated status</returns>
        public async Task<Asset> CreateAssetAsync(Asset asset)
        {
            // Auto-update status based on expiry
            UpdateAssetStatusBasedOnExpiry(asset);
            
            _context.Assets.Add(asset);
            await _context.SaveChangesAsync();
            return asset;
        }

        /// <summary>
        /// Updates an existing asset in the database.
        /// Automatically adjusts the status based on warranty expiry date.
        /// </summary>
        /// <param name="asset">The asset to update</param>
        /// <returns>The updated asset with corrected status</returns>
        public async Task<Asset> UpdateAssetAsync(Asset asset)
        {
            // Auto-update status based on expiry
            UpdateAssetStatusBasedOnExpiry(asset);
            
            _context.Entry(asset).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return asset;
        }
        
        /// <summary>
        /// Updates an asset's status based on its warranty expiry date.
        /// Implements intelligent status management:
        /// - Sets status to "Expired" if warranty has passed
        /// - Reverts "Expired" status to "Available" if warranty is extended
        /// - Preserves "Retired" status regardless of warranty status
        /// </summary>
        /// <param name="asset">The asset to update</param>
        private void UpdateAssetStatusBasedOnExpiry(Asset asset)
        {
            // Only auto-update status if the asset is not manually set to Retired
            if (asset.Status != AssetStatus.Retired)
            {
                if (asset.IsExpired)
                {
                    asset.Status = AssetStatus.Expired;
                }
                else if (asset.Status == AssetStatus.Expired && !asset.IsExpired)
                {
                    // If asset was expired but warranty is now valid (maybe updated), set to Available
                    asset.Status = AssetStatus.Available;
                }
            }
        }

        /// <summary>
        /// Deletes an asset from the database if it has no active assignments.
        /// Implements business rule: assets with active assignments cannot be deleted.
        /// </summary>
        /// <param name="id">The ID of the asset to delete</param>
        /// <returns>True if the asset was deleted successfully, false if not found or has active assignments</returns>
        public async Task<bool> DeleteAssetAsync(int id)
        {
            var asset = await _context.Assets.FindAsync(id);
            if (asset == null)
                return false;

            // Check if asset has active assignments
            var hasActiveAssignments = await _context.AssetAssignments
                .AnyAsync(aa => aa.AssetId == id && aa.IsActive);

            if (hasActiveAssignments)
                return false; // Cannot delete asset with active assignments

            _context.Assets.Remove(asset);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Searches for assets based on multiple criteria.
        /// Supports filtering by asset type, status, serial number, and assigned employee.
        /// </summary>
        /// <param name="assetType">Filter by asset type (partial match)</param>
        /// <param name="status">Filter by asset status</param>
        /// <param name="serialNumber">Filter by serial number (partial match)</param>
        /// <param name="assignedEmployee">Filter by assigned employee name (partial match)</param>
        /// <returns>A collection of assets matching the search criteria</returns>
        public async Task<IEnumerable<Asset>> SearchAssetsAsync(string? assetType = null, AssetStatus? status = null, string? serialNumber = null, string? assignedEmployee = null)
        {
            var query = _context.Assets
                .Include(a => a.AssetAssignments)
                .ThenInclude(aa => aa.Employee)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(assetType))
            {
                query = query.Where(a => a.AssetType.Contains(assetType));
            }

            if (status.HasValue)
            {
                query = query.Where(a => a.Status == status.Value);
            }

            if (!string.IsNullOrWhiteSpace(serialNumber))
            {
                query = query.Where(a => a.SerialNumber.Contains(serialNumber));
            }

            if (!string.IsNullOrWhiteSpace(assignedEmployee))
            {
                query = query.Where(a => a.AssetAssignments
                    .Any(aa => aa.IsActive && aa.Employee.FullName.Contains(assignedEmployee)));
            }

            return await query.OrderBy(a => a.AssetName).ToListAsync();
        }

        /// <summary>
        /// Retrieves all assets that are currently available for assignment.
        /// Only returns assets with "Available" status.
        /// </summary>
        /// <returns>A collection of available assets</returns>
        public async Task<IEnumerable<Asset>> GetAvailableAssetsAsync()
        {
            return await _context.Assets
                .Where(a => a.Status == AssetStatus.Available)
                .OrderBy(a => a.AssetName)
                .ToListAsync();
        }

        /// <summary>
        /// Checks if an asset with the specified ID exists in the database.
        /// </summary>
        /// <param name="id">The asset ID to check</param>
        /// <returns>True if the asset exists, false otherwise</returns>
        public async Task<bool> AssetExistsAsync(int id)
        {
            return await _context.Assets.AnyAsync(a => a.Id == id);
        }

        /// <summary>
        /// Checks if a serial number already exists in the database.
        /// Optionally excludes a specific asset ID from the check (useful for updates).
        /// </summary>
        /// <param name="serialNumber">The serial number to check</param>
        /// <param name="excludeId">Optional asset ID to exclude from the check</param>
        /// <returns>True if the serial number exists, false otherwise</returns>
        public async Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeId = null)
        {
            var query = _context.Assets.Where(a => a.SerialNumber == serialNumber);
            
            if (excludeId.HasValue)
            {
                query = query.Where(a => a.Id != excludeId.Value);
            }
            
            return await query.AnyAsync();
        }
    }
}

