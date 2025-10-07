using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Data;
using AssetManagementApp.Models;

namespace AssetManagementApp.Services
{
    /// <summary>
    /// Service class for managing employee operations including CRUD operations,
    /// search functionality, and business rule enforcement.
    /// Handles employee lifecycle management and assignment tracking.
    /// </summary>
    public class EmployeeService : IEmployeeService
    {
        private readonly ApplicationDbContext _context;

        /// <summary>
        /// Initializes a new instance of the EmployeeService class.
        /// </summary>
        /// <param name="context">The database context for employee operations</param>
        public EmployeeService(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Retrieves all employees from the database ordered by full name.
        /// </summary>
        /// <returns>A collection of all employees</returns>
        public async Task<IEnumerable<Employee>> GetAllEmployeesAsync()
        {
            return await _context.Employees
                .OrderBy(e => e.FullName)
                .ToListAsync();
        }

        /// <summary>
        /// Retrieves a specific employee by ID, including their asset assignment history.
        /// </summary>
        /// <param name="id">The unique identifier of the employee</param>
        /// <returns>The employee with the specified ID, or null if not found</returns>
        public async Task<Employee?> GetEmployeeByIdAsync(int id)
        {
            return await _context.Employees
                .Include(e => e.AssetAssignments)
                .ThenInclude(aa => aa.Asset)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        /// <summary>
        /// Creates a new employee in the database.
        /// </summary>
        /// <param name="employee">The employee to create</param>
        /// <returns>The created employee</returns>
        public async Task<Employee> CreateEmployeeAsync(Employee employee)
        {
            _context.Employees.Add(employee);
            await _context.SaveChangesAsync();
            return employee;
        }

        /// <summary>
        /// Updates an existing employee in the database.
        /// </summary>
        /// <param name="employee">The employee to update</param>
        /// <returns>The updated employee</returns>
        public async Task<Employee> UpdateEmployeeAsync(Employee employee)
        {
            _context.Entry(employee).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return employee;
        }

        /// <summary>
        /// Deletes an employee from the database if they have no active asset assignments.
        /// Implements business rule: employees with active assignments cannot be deleted.
        /// </summary>
        /// <param name="id">The ID of the employee to delete</param>
        /// <returns>True if the employee was deleted successfully, false if not found or has active assignments</returns>
        public async Task<bool> DeleteEmployeeAsync(int id)
        {
            var employee = await _context.Employees.FindAsync(id);
            if (employee == null)
                return false;

            // Check if employee has active asset assignments
            var hasActiveAssignments = await _context.AssetAssignments
                .AnyAsync(aa => aa.EmployeeId == id && aa.IsActive);

            if (hasActiveAssignments)
                return false; // Cannot delete employee with active assignments

            _context.Employees.Remove(employee);
            await _context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Searches for employees based on a search term.
        /// Searches across full name, department, email, and designation fields.
        /// </summary>
        /// <param name="searchTerm">The term to search for (partial match)</param>
        /// <returns>A collection of employees matching the search criteria</returns>
        public async Task<IEnumerable<Employee>> SearchEmployeesAsync(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return await GetAllEmployeesAsync();

            return await _context.Employees
                .Where(e => e.FullName.Contains(searchTerm) ||
                           e.Department.Contains(searchTerm) ||
                           e.Email.Contains(searchTerm) ||
                           e.Designation.Contains(searchTerm))
                .OrderBy(e => e.FullName)
                .ToListAsync();
        }

        /// <summary>
        /// Checks if an employee with the specified ID exists in the database.
        /// </summary>
        /// <param name="id">The employee ID to check</param>
        /// <returns>True if the employee exists, false otherwise</returns>
        public async Task<bool> EmployeeExistsAsync(int id)
        {
            return await _context.Employees.AnyAsync(e => e.Id == id);
        }
    }
}

