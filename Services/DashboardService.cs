using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Data;
using AssetManagementApp.Models;
using Dapper;
using System.Data;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Service class for generating dashboard data and statistics.
    /// Uses Dapper for high-performance read queries to optimize dashboard loading.
    /// Provides comprehensive asset statistics, charts, and recent activity data.
    /// </summary>
    public class DashboardService : IDashboardService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the DashboardService class.
        /// </summary>
        /// <param name="context">The database context for dashboard operations</param>
        public DashboardService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves comprehensive dashboard data including asset statistics, charts, and recent activities.
        /// Uses Dapper for high-performance queries to ensure fast dashboard loading.
        /// </summary>
        /// <returns>A DashboardData object containing all dashboard information</returns>
        public async Task<DashboardData> GetDashboardDataAsync()
        {
            var dashboardData = new DashboardData();

            // Use Dapper for high-performance read queries for dashboard statistics
            using var connection = _context.Database.GetDbConnection();
            
            // Get basic counts using Dapper for better performance
            var countsSql = @"
                SELECT 
                    COUNT(*) as TotalAssets,
                    SUM(CASE WHEN Status = 'Available' THEN 1 ELSE 0 END) as AvailableAssets,
                    SUM(CASE WHEN Status = 'Assigned' THEN 1 ELSE 0 END) as AssignedAssets,
                    SUM(CASE WHEN Status = 'UnderRepair' THEN 1 ELSE 0 END) as UnderRepairAssets,
                    SUM(CASE WHEN Status = 'Retired' THEN 1 ELSE 0 END) as RetiredAssets,
                    SUM(CASE WHEN IsSpare = 1 THEN 1 ELSE 0 END) as SpareAssets
                FROM Assets";

            var counts = await connection.QueryFirstAsync<DashboardCounts>(countsSql);
            dashboardData.TotalAssets = counts.TotalAssets;
            dashboardData.AvailableAssets = counts.AvailableAssets;
            dashboardData.AssignedAssets = counts.AssignedAssets;
            dashboardData.UnderRepairAssets = counts.UnderRepairAssets;
            dashboardData.RetiredAssets = counts.RetiredAssets;
            dashboardData.SpareAssets = counts.SpareAssets;

            // Get assets by type using Dapper
            var assetTypesSql = "SELECT AssetType as Type, COUNT(*) as Count FROM Assets GROUP BY AssetType";
            var assetTypesResult = await connection.QueryAsync<AssetTypeCount>(assetTypesSql);
            dashboardData.AssetsByType = assetTypesResult.ToDictionary(x => x.Type, x => x.Count);

            // Get recent assets (last 10)
            dashboardData.RecentAssets = await _context.Assets
                .OrderByDescending(a => a.CreatedDate)
                .Take(10)
                .ToListAsync();

            // Get recent assignments (last 10)
            dashboardData.RecentAssignments = await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .OrderByDescending(aa => aa.AssignedDate)
                .Take(10)
                .ToListAsync();

            // Get assets nearing warranty expiry (within 3 months)
            var threeMonthsFromNow = DateTime.UtcNow.AddMonths(3);
            dashboardData.AssetsNearingWarrantyExpiry = await _context.Assets
                .Where(a => a.WarrantyExpiryDate.HasValue && 
                           a.WarrantyExpiryDate.Value <= threeMonthsFromNow &&
                           a.WarrantyExpiryDate.Value > DateTime.UtcNow)
                .OrderBy(a => a.WarrantyExpiryDate)
                .ToListAsync();

            return dashboardData;
        }
    }
}

