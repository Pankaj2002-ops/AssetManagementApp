using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Models;

namespace AssetManagementApp.Data
{
    /// <summary>
    /// Static class responsible for seeding initial data into the database.
    /// Creates default admin user and sample data for development and testing purposes.
    /// Ensures the application has working data immediately after setup.
    /// </summary>
    public static class DataSeeder
    {
        /// <summary>
        /// Main seeding method that orchestrates the creation of all initial data.
        /// Creates database, admin user, and sample business data.
        /// Safe to run multiple times - checks for existing data before seeding.
        /// </summary>
        /// <param name="context">The database context for data operations</param>
        /// <param name="userManager">The user manager for creating Identity users</param>
        public static async Task SeedAsync(ApplicationDbContext context, UserManager<IdentityUser> userManager)
        {
            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Seed admin user
            await SeedAdminUser(userManager);

            // Seed sample data
            await SeedEmployees(context);
            await SeedAssets(context);
            await SeedAssetAssignments(context);
        }

        /// <summary>
        /// Creates the default admin user for the application.
        /// Uses predefined credentials for initial system access.
        /// Only creates the user if it doesn't already exist.
        /// </summary>
        /// <param name="userManager">The user manager for creating Identity users</param>
        private static async Task SeedAdminUser(UserManager<IdentityUser> userManager)
        {
            var adminEmail = "admin@assetmanagement.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                await userManager.CreateAsync(adminUser, "Admin@123");
            }
        }

        /// <summary>
        /// Seeds sample employee data into the database.
        /// Creates a diverse set of employees across different departments.
        /// Only runs if no employees exist in the database.
        /// </summary>
        /// <param name="context">The database context for employee operations</param>
        private static async Task SeedEmployees(ApplicationDbContext context)
        {
            if (await context.Employees.AnyAsync())
                return;

            var employees = new List<Employee>
            {
                new Employee
                {
                    FullName = "John Smith",
                    Department = "IT",
                    Email = "john.smith@company.com",
                    PhoneNumber = "+1-555-0101",
                    Designation = "Software Developer",
                    Status = EmployeeStatus.Active
                },
                new Employee
                {
                    FullName = "Sarah Johnson",
                    Department = "HR",
                    Email = "sarah.johnson@company.com",
                    PhoneNumber = "+1-555-0102",
                    Designation = "HR Manager",
                    Status = EmployeeStatus.Active
                },
                new Employee
                {
                    FullName = "Mike Davis",
                    Department = "Finance",
                    Email = "mike.davis@company.com",
                    PhoneNumber = "+1-555-0103",
                    Designation = "Financial Analyst",
                    Status = EmployeeStatus.Active
                },
                new Employee
                {
                    FullName = "Emily Wilson",
                    Department = "IT",
                    Email = "emily.wilson@company.com",
                    PhoneNumber = "+1-555-0104",
                    Designation = "System Administrator",
                    Status = EmployeeStatus.Active
                },
                new Employee
                {
                    FullName = "Robert Brown",
                    Department = "Marketing",
                    Email = "robert.brown@company.com",
                    PhoneNumber = "+1-555-0105",
                    Designation = "Marketing Specialist",
                    Status = EmployeeStatus.Inactive
                }
            };

            context.Employees.AddRange(employees);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAssets(ApplicationDbContext context)
        {
            if (await context.Assets.AnyAsync())
                return;

            var assets = new List<Asset>
            {
                new Asset
                {
                    AssetName = "Dell Laptop",
                    AssetType = "Laptop",
                    MakeModel = "Dell Inspiron 15 3000",
                    SerialNumber = "DL001234567",
                    PurchaseDate = DateTime.Now.AddMonths(-12),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(24),
                    Condition = AssetCondition.Good,
                    Status = AssetStatus.Available,
                    IsSpare = false,
                    Specifications = "Intel i5, 8GB RAM, 256GB SSD"
                },
                new Asset
                {
                    AssetName = "HP Desktop",
                    AssetType = "Desktop",
                    MakeModel = "HP EliteDesk 800",
                    SerialNumber = "HP001234567",
                    PurchaseDate = DateTime.Now.AddMonths(-18),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(6),
                    Condition = AssetCondition.Good,
                    Status = AssetStatus.Assigned,
                    IsSpare = false,
                    Specifications = "Intel i7, 16GB RAM, 512GB SSD"
                },
                new Asset
                {
                    AssetName = "iPhone 14",
                    AssetType = "Mobile",
                    MakeModel = "Apple iPhone 14",
                    SerialNumber = "IP001234567",
                    PurchaseDate = DateTime.Now.AddMonths(-6),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(18),
                    Condition = AssetCondition.New,
                    Status = AssetStatus.Assigned,
                    IsSpare = false,
                    Specifications = "128GB, Blue"
                },
                new Asset
                {
                    AssetName = "Canon Printer",
                    AssetType = "Printer",
                    MakeModel = "Canon PIXMA G3020",
                    SerialNumber = "CN001234567",
                    PurchaseDate = DateTime.Now.AddMonths(-24),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(-12),
                    Condition = AssetCondition.NeedsRepair,
                    Status = AssetStatus.UnderRepair,
                    IsSpare = false,
                    Specifications = "All-in-One Wireless Ink Tank Printer"
                },
                new Asset
                {
                    AssetName = "Monitor",
                    AssetType = "Monitor",
                    MakeModel = "Samsung 24-inch",
                    SerialNumber = "SM001234567",
                    PurchaseDate = DateTime.Now.AddMonths(-8),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(16),
                    Condition = AssetCondition.Good,
                    Status = AssetStatus.Available,
                    IsSpare = true,
                    Specifications = "24-inch Full HD LED Monitor"
                },
                new Asset
                {
                    AssetName = "Old Laptop",
                    AssetType = "Laptop",
                    MakeModel = "Lenovo ThinkPad",
                    SerialNumber = "LN001234567",
                    PurchaseDate = DateTime.Now.AddMonths(-48),
                    WarrantyExpiryDate = DateTime.Now.AddMonths(-36),
                    Condition = AssetCondition.Damaged,
                    Status = AssetStatus.Retired,
                    IsSpare = false,
                    Specifications = "Intel i3, 4GB RAM, 250GB HDD"
                }
            };

            context.Assets.AddRange(assets);
            await context.SaveChangesAsync();
        }

        private static async Task SeedAssetAssignments(ApplicationDbContext context)
        {
            if (await context.AssetAssignments.AnyAsync())
                return;

            var employees = await context.Employees.ToListAsync();
            var assets = await context.Assets.Where(a => a.Status == AssetStatus.Assigned).ToListAsync();

            if (employees.Any() && assets.Any())
            {
                var assignments = new List<AssetAssignment>
                {
                    new AssetAssignment
                    {
                        AssetId = assets[0].Id,
                        EmployeeId = employees[0].Id,
                        AssignedDate = DateTime.Now.AddDays(-30),
                        Notes = "Assigned for development work",
                        IsActive = true
                    },
                    new AssetAssignment
                    {
                        AssetId = assets[1].Id,
                        EmployeeId = employees[1].Id,
                        AssignedDate = DateTime.Now.AddDays(-15),
                        Notes = "Company phone for business use",
                        IsActive = true
                    }
                };

                context.AssetAssignments.AddRange(assignments);
                await context.SaveChangesAsync();
            }
        }
    }
}

