using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Interface for asset management operations.
    /// Defines the contract for CRUD operations, search functionality, and intelligent asset lifecycle management.
    /// Implementations should handle automatic status updates based on warranty expiry dates.
    /// </summary>
    public interface IAssetService
    {
        /// <summary>Retrieves all assets with automatic status updates</summary>
        Task<IEnumerable<Asset>> GetAllAssetsAsync();
        
        /// <summary>Gets a specific asset by ID with related assignment data</summary>
        Task<Asset?> GetAssetByIdAsync(int id);
        
        /// <summary>Creates a new asset with automatic status management</summary>
        Task<Asset> CreateAssetAsync(Asset asset);
        
        /// <summary>Updates an existing asset with automatic status management</summary>
        Task<Asset> UpdateAssetAsync(Asset asset);
        
        /// <summary>Deletes an asset if it has no active assignments</summary>
        Task<bool> DeleteAssetAsync(int id);
        
        /// <summary>Searches assets by multiple criteria with flexible filtering</summary>
        Task<IEnumerable<Asset>> SearchAssetsAsync(string? assetType = null, AssetStatus? status = null, string? serialNumber = null, string? assignedEmployee = null);
        
        /// <summary>Gets all assets available for assignment</summary>
        Task<IEnumerable<Asset>> GetAvailableAssetsAsync();
        
        /// <summary>Checks if an asset exists by ID</summary>
        Task<bool> AssetExistsAsync(int id);
        
        /// <summary>Validates serial number uniqueness with optional exclusion</summary>
        Task<bool> SerialNumberExistsAsync(string serialNumber, int? excludeId = null);
        
        /// <summary>Updates all asset statuses based on warranty expiry dates</summary>
        Task UpdateAllAssetStatusesAsync();
    }
}

