using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    public interface IAssetAssignmentService
    {
        Task<IEnumerable<AssetAssignment>> GetAllAssignmentsAsync();
        Task<AssetAssignment?> GetAssignmentByIdAsync(int id);
        Task<AssetAssignment> AssignAssetAsync(int assetId, int employeeId, string notes = "");
        Task<bool> ReturnAssetAsync(int assignmentId, string notes = "");
        Task<IEnumerable<AssetAssignment>> GetActiveAssignmentsAsync();
        Task<IEnumerable<AssetAssignment>> GetAssignmentHistoryByAssetAsync(int assetId);
        Task<IEnumerable<AssetAssignment>> GetAssignmentHistoryByEmployeeAsync(int employeeId);
        Task<AssetAssignment?> GetActiveAssignmentByAssetAsync(int assetId);
    }
}

