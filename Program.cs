using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using AssetManagementApp.Data;
using AssetManagementApp.Services;

// Create the web application builder with command line arguments
var builder = WebApplication.CreateBuilder(args);

// Configure database services
// SQLite database configuration with connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(connectionString));

// Add database developer page exception filter for detailed error pages in development
builder.Services.AddDatabaseDeveloperPageExceptionFilter();

// Configure ASP.NET Core Identity for user authentication and authorization
// Disabled email confirmation requirement for simplified user registration
builder.Services.AddDefaultIdentity<IdentityUser>(options => options.SignIn.RequireConfirmedAccount = false)
    .AddEntityFrameworkStores<ApplicationDbContext>();

// Add Razor Pages support for Identity UI and other pages
builder.Services.AddRazorPages();

// Add Blazor Server-Side support for interactive components
builder.Services.AddServerSideBlazor();

// Add MVC Controllers support for API endpoints (e.g., LoginController)
builder.Services.AddControllers();

// Register application services with dependency injection container
// All services are registered as Scoped to ensure proper Entity Framework context lifecycle
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAssetService, AssetService>();
builder.Services.AddScoped<IAssetAssignmentService, AssetAssignmentService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();
builder.Services.AddScoped<IReportService, ReportService>();

// Build the web application
var app = builder.Build();

// Configure the HTTP request pipeline middleware
// Different configurations for development vs production environments
if (app.Environment.IsDevelopment())
{
    // Development: Show detailed database error pages for Entity Framework migrations
    app.UseMigrationsEndPoint();
}
else
{
    // Production: Use generic error handler and enforce HTTPS security
    app.UseExceptionHandler("/Error");
    app.UseHsts(); // HTTP Strict Transport Security
}

// Force HTTPS redirection for security
app.UseHttpsRedirection();

// Serve static files (CSS, JS, images) from wwwroot
app.UseStaticFiles();

// Enable routing for controllers and pages
app.UseRouting();

// Authentication middleware - must come before authorization
app.UseAuthentication();

// Authorization middleware - checks user permissions
app.UseAuthorization();

// Map endpoints for different types of requests
app.MapRazorPages();        // Identity pages and other Razor pages
app.MapBlazorHub();         // SignalR hub for Blazor Server communication
app.MapControllers();       // API controllers (e.g., LoginController)
app.MapFallbackToPage("/_Host"); // Default fallback for Blazor routing

// Initialize database with seed data
// Creates default user account and sample data for development/testing
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    var userManager = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
    await DataSeeder.SeedAsync(context, userManager);
}

// Start the web application
app.Run();

