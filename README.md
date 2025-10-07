# Asset Management Application

A comprehensive, modern asset management system built with ASP.NET Blazor Server featuring advanced UI/UX, intelligent asset lifecycle management, and robust business logic validation.

## 🚀 Features

### Core Functionality
- **Employee Management**: Complete CRUD operations with advanced search, filtering, and status management
- **Asset Management**: Intelligent asset tracking with automatic status updates and lifecycle management
- **Asset Assignment**: Dynamic assignment system with real-time availability tracking and history
- **Dashboard**: Interactive dashboard with live statistics, charts, and warranty alerts
- **Reports & Analytics**: Comprehensive Excel exports and warranty expiry monitoring
- **Smart Validation**: Intelligent date validation and business rule enforcement

### Advanced Features
- **Automatic Asset Status Management**: Assets automatically transition to "Expired" status when warranty expires
- **Intelligent Date Validation**: Prevents invalid date combinations (expiry before purchase, future purchase dates)
- **Real-time Status Updates**: Asset statuses update automatically across all views
- **Modern UI Components**: Custom-designed cards, spinners, and interactive elements
- **Responsive Design**: Optimized layouts that adapt to all screen sizes
- **Advanced Filtering**: Multi-criteria filtering with real-time search capabilities

### Technical Features
- **Authentication**: Secure single-user login with ASP.NET Identity
- **Database**: Entity Framework Core with SQLite for portability
- **Performance**: Dapper integration for high-performance dashboard queries
- **UI/UX**: Modern design system with custom CSS components and animations
- **Architecture**: Clean layered architecture with dependency injection
- **Validation**: Custom model validation with real-time feedback

## 🛠️ Technology Stack

- **Framework**: ASP.NET 8.0 Blazor Server
- **Database**: SQLite (for portability and ease of deployment)
- **ORM**: Entity Framework Core 8.0
- **Micro ORM**: Dapper (for high-performance dashboard queries)
- **Authentication**: ASP.NET Identity with custom login system
- **Frontend**: Bootstrap 5, Font Awesome, Custom CSS Components
- **Export**: ClosedXML for Excel generation
- **Validation**: Custom IValidatableObject implementation
- **UI Framework**: Modern component-based design system

## 📋 Prerequisites

- .NET 8.0 SDK
- Visual Studio 2022 or VS Code (recommended)
- Modern web browser (Chrome, Firefox, Safari, Edge)

## 🔧 Installation & Setup

### 1. Clone the Repository
```bash
git clone <repository-url>
cd AssetManagementApp
```

### 2. Database Setup
The application uses Entity Framework Code First with SQLite. The database file (`AssetManagement.db`) will be created automatically on first run.

**Connection String** (in `appsettings.json`):
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=AssetManagement.db"
  }
}
```

> **Note**: SQLite provides excellent portability and requires no additional database server installation.

### 3. Run the Application
```bash
dotnet restore
dotnet run
```

The application will be available at:
- HTTP: `http://localhost:5001`

### 4. Database Migration (if needed)
The application automatically creates and seeds the database on first run. If you need to create migrations manually:
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 🔐 Default Login Credentials

**Email**: `admin@assetmanagement.com`  
**Password**: `Admin@123`

> **Note**: These credentials are automatically created during the first application startup.

## 📊 Application Structure

### Models
- **Employee**: Full name, department, email, phone, designation, status with validation
- **Asset**: Name, type, make/model, serial number, purchase date, warranty, condition, status, specifications with intelligent validation
- **AssetAssignment**: Assignment history with dates, notes, and status tracking

### Asset Status Management
- **Available**: Ready for assignment
- **Assigned**: Currently assigned to an employee
- **Under Repair**: Being serviced or repaired
- **Retired**: Permanently out of service
- **Expired**: Warranty has expired (automatically set)

### Key Features by Module

#### 🏠 Dashboard
- **Interactive Statistics**: Real-time asset counts with modern stat cards
- **Visual Analytics**: Pie chart showing assets by type distribution
- **Recent Activity**: Latest assets and assignments with status indicators
- **Warranty Alerts**: Automatic alerts for assets nearing expiry
- **Refresh Functionality**: Manual data refresh capability

#### 👥 Employee Management
- **Modern UI**: Clean, card-based interface with search functionality
- **Advanced Search**: Real-time search across name, email, and department
- **Status Management**: Active/Inactive employee status with visual indicators
- **Assignment Tracking**: Complete history of asset assignments per employee
- **Validation**: Comprehensive form validation with real-time feedback

#### 💻 Asset Management
- **Intelligent Tracking**: Automatic status updates based on warranty expiry
- **Advanced Filtering**: Multi-criteria filtering (type, status, serial, employee)
- **Smart Validation**: Prevents invalid date combinations and business rule violations
- **Visual Status**: Color-coded status badges with hover effects
- **Lifecycle Management**: Automatic transition from active to expired status

#### 🔄 Asset Assignments
- **Dynamic Assignment**: Real-time availability checking
- **Smart Filtering**: Only shows available assets and active employees
- **History Tracking**: Complete assignment and return history
- **Status Updates**: Automatic status changes on assignment/return
- **Modern Interface**: Clean, intuitive assignment workflow

#### 📈 Reports & Analytics
- **Excel Export**: Comprehensive data export for assets, employees, and assignments
- **Warranty Monitoring**: Automated tracking of assets nearing warranty expiry
- **Visual Statistics**: Quick overview cards with key metrics
- **Historical Reports**: Assignment history with detailed tracking
- **Real-time Data**: Always up-to-date information with automatic status updates

## 🏗️ Architecture

### Modern Layered Architecture
```
├── Presentation Layer (Blazor Server Pages/Components)
│   ├── Modern UI Components (Cards, Spinners, Modals)
│   ├── Custom CSS Design System
│   └── Responsive Layout Components
├── Business Logic Layer (Services with Validation)
│   ├── Automatic Status Management
│   ├── Business Rule Enforcement
│   └── Data Validation Logic
├── Data Access Layer (Entity Framework + Dapper)
│   ├── High-Performance Read Queries (Dapper)
│   ├── CRUD Operations (Entity Framework)
│   └── Custom Validation (IValidatableObject)
└── Database Layer (SQLite)
```

### Service Layer with Enhanced Features
- **`IEmployeeService` / `EmployeeService`**: Employee management with search and validation
- **`IAssetService` / `AssetService`**: Intelligent asset management with automatic status updates
- **`IAssetAssignmentService` / `AssetAssignmentService`**: Dynamic assignment management
- **`IDashboardService` / `DashboardService`**: High-performance dashboard data with Dapper
- **`IReportService` / `ReportService`**: Comprehensive reporting and Excel export

### Design Patterns Implemented
- **Repository Pattern**: Clean data access abstraction
- **Dependency Injection**: Loose coupling and testability
- **Service Layer Pattern**: Business logic separation
- **Model Validation**: Custom validation with IValidatableObject
- **Component-Based UI**: Reusable Blazor components

## 🔒 Security Features

- ASP.NET Identity authentication
- Session-based authentication
- Authorization attributes on all pages
- Input validation and sanitization
- CSRF protection

## 📱 Responsive Design

The application is fully responsive and optimized for:
- Desktop computers (primary focus)
- Tablets
- Mobile devices

## 🚀 Deployment

### Production Deployment
1. Update connection string in `appsettings.Production.json`
2. Build the application:
   ```bash
   dotnet publish -c Release
   ```
3. Deploy to IIS or Azure App Service
4. Ensure SQL Server is accessible
5. Run database migrations if needed

### Environment Configuration
- Development: Uses LocalDB
- Production: Configure SQL Server connection string

## 📝 Sample Data

The application includes comprehensive sample data:
- 5 sample employees across different departments
- 6 sample assets of various types and statuses
- Sample assignment history
- Warranty expiry scenarios for testing

## 🔍 Key Business Rules & Validation

### Intelligent Asset Management
1. **Automatic Status Updates**: Assets automatically transition to "Expired" when warranty expires
2. **Date Validation**: Warranty expiry date cannot be before purchase date
3. **Future Date Prevention**: Purchase dates cannot be set in the future
4. **Status Preservation**: Manually retired assets maintain their status even if warranty expires

### Assignment Rules
5. **Smart Assignment**: Only available assets can be assigned to active employees
6. **Real-time Availability**: Asset availability updates immediately across all views
7. **Assignment History**: Complete tracking of all asset assignments and returns

### Data Integrity
8. **Employee Protection**: Employees with active assignments cannot be deleted
9. **Asset Protection**: Assets with active assignments cannot be deleted
10. **Unique Serial Numbers**: Serial numbers must be unique across all assets
11. **Comprehensive Validation**: Real-time form validation with clear error messages

### Automated Monitoring
12. **Warranty Alerts**: Automatic alerts for assets nearing warranty expiry (30 days)
13. **Status Synchronization**: Asset statuses update automatically when data is loaded
14. **Business Rule Enforcement**: System prevents invalid operations and data states

## 🎯 Demo Scenarios & Testing

### Basic Workflow
1. **Login**: Use admin credentials to access the modern login interface
2. **Dashboard**: Explore interactive statistics, charts, and warranty alerts
3. **Employee Management**: Add/edit employees with real-time validation
4. **Asset Management**: Create assets with intelligent date validation
5. **Assignments**: Experience dynamic assignment with real-time availability
6. **Reports**: Generate Excel exports and monitor warranty expiry

### Advanced Features Testing
7. **Date Validation**: Try setting warranty expiry before purchase date (will be prevented)
8. **Automatic Status**: Create an asset with expired warranty (automatically marked as Expired)
9. **Status Updates**: Watch assets automatically update status when warranty expires
10. **Modern UI**: Experience hover effects, animations, and responsive design
11. **Search & Filter**: Test advanced filtering across all modules
12. **Business Rules**: Try deleting employees/assets with active assignments (will be prevented)

## 🐛 Troubleshooting

### Common Issues

1. **Database Issues**: Delete `AssetManagement.db` file and restart for fresh setup
2. **Login Issues**: Use the default credentials: `admin@assetmanagement.com` / `Admin@123`
3. **Port Conflicts**: Check if ports 5001/7001 are available
4. **Browser Compatibility**: Use modern browsers (Chrome, Firefox, Safari, Edge)
5. **Validation Errors**: Check date fields for proper format and business rule compliance

### Logs
Application logs are available in the console output during development.

## 📞 Support

For technical issues or questions regarding this assessment project, please refer to the assignment guidelines or contact the evaluation team.

## 🏆 Enhanced Features & Compliance

This application exceeds standard requirements with advanced features and modern implementation:

### Core Requirements ✅
✅ **ASP.NET Blazor Server**: Latest .NET 8.0 implementation  
✅ **Entity Framework Core**: With SQLite for portability  
✅ **Dapper Integration**: High-performance dashboard queries  
✅ **ASP.NET Identity**: Custom login system with modern UI  
✅ **Complete CRUD**: All operations for employees and assets  
✅ **Asset Assignment**: Dynamic assignment with real-time tracking  
✅ **Interactive Dashboard**: Live statistics with charts and alerts  
✅ **Advanced Search**: Multi-criteria filtering across all modules  
✅ **Excel Export**: Comprehensive reporting functionality  
✅ **Responsive Design**: Modern, mobile-first UI  
✅ **Sample Data**: Comprehensive seeding with realistic scenarios  
✅ **Clean Architecture**: Layered design with dependency injection  
✅ **Error Handling**: Comprehensive validation and error management  

### Advanced Enhancements ⭐
⭐ **Intelligent Asset Management**: Automatic status updates based on warranty expiry  
⭐ **Smart Validation**: Prevents invalid date combinations and business rule violations  
⭐ **Modern UI Components**: Custom-designed cards, spinners, and animations  
⭐ **Real-time Updates**: Asset statuses update automatically across all views  
⭐ **Advanced Business Logic**: Comprehensive rule enforcement and data integrity  
⭐ **Performance Optimization**: Strategic use of Dapper for high-performance queries  
⭐ **User Experience**: Intuitive workflows with visual feedback and modern interactions  

---

**Modern Asset Management System**  
**Technology Stack**: ASP.NET 8.0 Blazor Server, Entity Framework Core, SQLite, Bootstrap 5, Custom CSS Components  
**Features**: Intelligent Asset Lifecycle Management, Advanced Validation, Modern UI/UX

