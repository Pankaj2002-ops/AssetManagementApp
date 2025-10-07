using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    public interface IReportService
    {
        Task<byte[]> ExportAssetsToExcelAsync();
        Task<byte[]> ExportEmployeesToExcelAsync();
        Task<byte[]> ExportAssetAssignmentsToExcelAsync();
        Task<IEnumerable<Asset>> GetAssetsNearingWarrantyExpiryAsync(int months = 3);
        Task<IEnumerable<AssetAssignment>> GetAssetAssignmentHistoryAsync(int? assetId = null, int? employeeId = null);
    }
}

