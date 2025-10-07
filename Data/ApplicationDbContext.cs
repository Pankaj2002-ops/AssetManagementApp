using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Models;

namespace AssetManagementApp.Data
{
    /// <summary>
    /// Entity Framework database context for the Asset Management Application.
    /// Inherits from IdentityDbContext to provide ASP.NET Core Identity functionality.
    /// Manages all database entities and their relationships with proper configuration.
    /// </summary>
    public class ApplicationDbContext : IdentityDbContext
    {
        /// <summary>
        /// Initializes a new instance of the ApplicationDbContext class.
        /// </summary>
        /// <param name="options">The database context options</param>
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        /// <summary>
        /// Gets or sets the DbSet for Employee entities.
        /// Provides access to employee data in the database.
        /// </summary>
        public DbSet<Employee> Employees { get; set; }
        
        /// <summary>
        /// Gets or sets the DbSet for Asset entities.
        /// Provides access to asset data in the database.
        /// </summary>
        public DbSet<Asset> Assets { get; set; }
        
        /// <summary>
        /// Gets or sets the DbSet for AssetAssignment entities.
        /// Provides access to asset assignment data in the database.
        /// </summary>
        public DbSet<AssetAssignment> AssetAssignments { get; set; }

        /// <summary>
        /// Configures the database model and entity relationships.
        /// Defines constraints, indexes, and foreign key relationships.
        /// Ensures data integrity and optimal database performance.
        /// </summary>
        /// <param name="builder">The model builder used to configure the database model</param>
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Configure Employee entity with validation constraints and enum conversion
            builder.Entity<Employee>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Department).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PhoneNumber).HasMaxLength(20);
                entity.Property(e => e.Designation).IsRequired().HasMaxLength(50);
                entity.Property(e => e.Status).HasConversion<string>();
            });

            // Configure Asset entity with constraints, unique index, and enum conversions
            builder.Entity<Asset>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.AssetName).IsRequired().HasMaxLength(100);
                entity.Property(a => a.AssetType).IsRequired().HasMaxLength(50);
                entity.Property(a => a.MakeModel).HasMaxLength(100);
                entity.Property(a => a.SerialNumber).IsRequired().HasMaxLength(100);
                entity.Property(a => a.Specifications).HasMaxLength(1000);
                entity.Property(a => a.Condition).HasConversion<string>();
                entity.Property(a => a.Status).HasConversion<string>();
                
                // Ensure serial numbers are unique across all assets
                entity.HasIndex(a => a.SerialNumber).IsUnique();
            });

            // Configure AssetAssignment entity with foreign key relationships
            builder.Entity<AssetAssignment>(entity =>
            {
                entity.HasKey(aa => aa.Id);
                entity.Property(aa => aa.Notes).HasMaxLength(500);

                // Configure one-to-many relationship: Asset -> AssetAssignments
                entity.HasOne(aa => aa.Asset)
                    .WithMany(a => a.AssetAssignments)
                    .HasForeignKey(aa => aa.AssetId)
                    .OnDelete(DeleteBehavior.Cascade);

                // Configure one-to-many relationship: Employee -> AssetAssignments
                entity.HasOne(aa => aa.Employee)
                    .WithMany(e => e.AssetAssignments)
                    .HasForeignKey(aa => aa.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}

