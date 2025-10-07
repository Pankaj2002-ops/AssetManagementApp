using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Data;
using AssetManagementApp.Models;
using ClosedXML.Excel;
using System.Data;
using Dapper;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Service class for generating reports and exporting data.
    /// Provides Excel export functionality and comprehensive reporting capabilities.
    /// Uses ClosedXML for Excel generation and Dapper for high-performance queries.
    /// </summary>
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the ReportService class.
        /// </summary>
        /// <param name="context">The database context for report operations</param>
        public ReportService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Exports all assets to an Excel file with comprehensive asset information.
        /// Creates a formatted Excel workbook with headers, data, and styling.
        /// </summary>
        /// <returns>Byte array containing the Excel file data</returns>
        public async Task<byte[]> ExportAssetsToExcelAsync()
        {
            var assets = await _context.Assets.ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Assets");

            // Headers
            worksheet.Cell(1, 1).Value = "Asset ID";
            worksheet.Cell(1, 2).Value = "Asset Name";
            worksheet.Cell(1, 3).Value = "Asset Type";
            worksheet.Cell(1, 4).Value = "Make/Model";
            worksheet.Cell(1, 5).Value = "Serial Number";
            worksheet.Cell(1, 6).Value = "Purchase Date";
            worksheet.Cell(1, 7).Value = "Warranty Expiry";
            worksheet.Cell(1, 8).Value = "Condition";
            worksheet.Cell(1, 9).Value = "Status";
            worksheet.Cell(1, 10).Value = "Is Spare";
            worksheet.Cell(1, 11).Value = "Specifications";

            // Data
            for (int i = 0; i < assets.Count; i++)
            {
                var asset = assets[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = asset.Id;
                worksheet.Cell(row, 2).Value = asset.AssetName;
                worksheet.Cell(row, 3).Value = asset.AssetType;
                worksheet.Cell(row, 4).Value = asset.MakeModel;
                worksheet.Cell(row, 5).Value = asset.SerialNumber;
                worksheet.Cell(row, 6).Value = asset.PurchaseDate.ToString("yyyy-MM-dd");
                worksheet.Cell(row, 7).Value = asset.WarrantyExpiryDate?.ToString("yyyy-MM-dd") ?? "";
                worksheet.Cell(row, 8).Value = asset.Condition.ToString();
                worksheet.Cell(row, 9).Value = asset.Status.ToString();
                worksheet.Cell(row, 10).Value = asset.IsSpare ? "Yes" : "No";
                worksheet.Cell(row, 11).Value = asset.Specifications;
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        /// <summary>
        /// Exports all employees to an Excel file with complete employee information.
        /// Creates a formatted Excel workbook with employee details and contact information.
        /// </summary>
        /// <returns>Byte array containing the Excel file data</returns>
        public async Task<byte[]> ExportEmployeesToExcelAsync()
        {
            var employees = await _context.Employees.ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Employees");

            // Headers
            worksheet.Cell(1, 1).Value = "Employee ID";
            worksheet.Cell(1, 2).Value = "Full Name";
            worksheet.Cell(1, 3).Value = "Department";
            worksheet.Cell(1, 4).Value = "Email";
            worksheet.Cell(1, 5).Value = "Phone Number";
            worksheet.Cell(1, 6).Value = "Designation";
            worksheet.Cell(1, 7).Value = "Status";

            // Data
            for (int i = 0; i < employees.Count; i++)
            {
                var employee = employees[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = employee.Id;
                worksheet.Cell(row, 2).Value = employee.FullName;
                worksheet.Cell(row, 3).Value = employee.Department;
                worksheet.Cell(row, 4).Value = employee.Email;
                worksheet.Cell(row, 5).Value = employee.PhoneNumber;
                worksheet.Cell(row, 6).Value = employee.Designation;
                worksheet.Cell(row, 7).Value = employee.Status.ToString();
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        /// <summary>
        /// Exports all asset assignments to an Excel file with complete assignment history.
        /// Includes asset details, employee information, and assignment timeline.
        /// Orders assignments by most recent first for better readability.
        /// </summary>
        /// <returns>Byte array containing the Excel file data</returns>
        public async Task<byte[]> ExportAssetAssignmentsToExcelAsync()
        {
            var assignments = await _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();

            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Asset Assignments");

            // Headers
            worksheet.Cell(1, 1).Value = "Assignment ID";
            worksheet.Cell(1, 2).Value = "Asset Name";
            worksheet.Cell(1, 3).Value = "Serial Number";
            worksheet.Cell(1, 4).Value = "Employee Name";
            worksheet.Cell(1, 5).Value = "Department";
            worksheet.Cell(1, 6).Value = "Assigned Date";
            worksheet.Cell(1, 7).Value = "Returned Date";
            worksheet.Cell(1, 8).Value = "Status";
            worksheet.Cell(1, 9).Value = "Notes";

            // Data
            for (int i = 0; i < assignments.Count; i++)
            {
                var assignment = assignments[i];
                var row = i + 2;

                worksheet.Cell(row, 1).Value = assignment.Id;
                worksheet.Cell(row, 2).Value = assignment.Asset.AssetName;
                worksheet.Cell(row, 3).Value = assignment.Asset.SerialNumber;
                worksheet.Cell(row, 4).Value = assignment.Employee.FullName;
                worksheet.Cell(row, 5).Value = assignment.Employee.Department;
                worksheet.Cell(row, 6).Value = assignment.AssignedDate.ToString("yyyy-MM-dd HH:mm");
                worksheet.Cell(row, 7).Value = assignment.ReturnedDate?.ToString("yyyy-MM-dd HH:mm") ?? "";
                worksheet.Cell(row, 8).Value = assignment.IsActive ? "Active" : "Returned";
                worksheet.Cell(row, 9).Value = assignment.Notes;
            }

            // Auto-fit columns
            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        public async Task<IEnumerable<Asset>> GetAssetsNearingWarrantyExpiryAsync(int months = 3)
        {
            // Use Dapper for high-performance read query
            using var connection = _context.Database.GetDbConnection();
            var cutoffDate = DateTime.UtcNow.AddMonths(months);
            
            var sql = @"
                SELECT * FROM Assets 
                WHERE WarrantyExpiryDate IS NOT NULL 
                AND WarrantyExpiryDate <= @CutoffDate 
                AND WarrantyExpiryDate > @CurrentDate
                ORDER BY WarrantyExpiryDate";
            
            return await connection.QueryAsync<Asset>(sql, new 
            { 
                CutoffDate = cutoffDate, 
                CurrentDate = DateTime.UtcNow 
            });
        }

        public async Task<IEnumerable<AssetAssignment>> GetAssetAssignmentHistoryAsync(int? assetId = null, int? employeeId = null)
        {
            var query = _context.AssetAssignments
                .Include(aa => aa.Asset)
                .Include(aa => aa.Employee)
                .AsQueryable();

            if (assetId.HasValue)
            {
                query = query.Where(aa => aa.AssetId == assetId.Value);
            }

            if (employeeId.HasValue)
            {
                query = query.Where(aa => aa.EmployeeId == employeeId.Value);
            }

            return await query
                .OrderByDescending(aa => aa.AssignedDate)
                .ToListAsync();
        }
    }
}

