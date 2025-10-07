using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Interface for dashboard data operations.
    /// Provides high-performance data aggregation for dashboard statistics and visualizations.
    /// </summary>
    public interface IDashboardService
    {
        /// <summary>Retrieves comprehensive dashboard data including statistics, charts, and recent activities</summary>
        Task<DashboardData> GetDashboardDataAsync();
    }

    /// <summary>
    /// Comprehensive data model for dashboard display.
    /// Contains asset statistics, type distributions, recent activities, and warranty alerts.
    /// Optimized for dashboard performance with pre-calculated metrics.
    /// </summary>
    public class DashboardData
    {
        /// <summary>Total number of assets in the system</summary>
        public int TotalAssets { get; set; }
        
        /// <summary>Number of assets currently assigned to employees</summary>
        public int AssignedAssets { get; set; }
        
        /// <summary>Number of assets available for assignment</summary>
        public int AvailableAssets { get; set; }
        
        /// <summary>Number of assets under repair or maintenance</summary>
        public int UnderRepairAssets { get; set; }
        
        /// <summary>Number of retired assets</summary>
        public int RetiredAssets { get; set; }
        
        /// <summary>Number of spare assets in inventory</summary>
        public int SpareAssets { get; set; }
        
        /// <summary>Asset distribution by type for pie chart visualization</summary>
        public Dictionary<string, int> AssetsByType { get; set; } = new();
        
        /// <summary>Recently added assets for activity feed</summary>
        public List<Asset> RecentAssets { get; set; } = new();
        
        /// <summary>Recent asset assignments for activity tracking</summary>
        public List<AssetAssignment> RecentAssignments { get; set; } = new();
        
        /// <summary>Assets with warranties expiring within 30 days</summary>
        public List<Asset> AssetsNearingWarrantyExpiry { get; set; } = new();
    }

    /// <summary>
    /// Data model for Dapper query results containing asset count statistics.
    /// Used for high-performance dashboard data retrieval.
    /// </summary>
    public class DashboardCounts
    {
        public int TotalAssets { get; set; }
        public int AvailableAssets { get; set; }
        public int AssignedAssets { get; set; }
        public int UnderRepairAssets { get; set; }
        public int RetiredAssets { get; set; }
        public int SpareAssets { get; set; }
    }

    /// <summary>
    /// Data model for asset type distribution queries.
    /// Used for generating pie chart data efficiently.
    /// </summary>
    public class AssetTypeCount
    {
        public string Type { get; set; } = string.Empty;
        public int Count { get; set; }
    }
}

