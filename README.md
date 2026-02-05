# Employee Directory

A professional ASP.NET MVC & Web API application for managing an employee directory, built with .NET Framework 4.8 and Microsoft SQL Server.

![.NET Framework](https://img.shields.io/badge/.NET%20Framework-4.8-blue)
![ASP.NET MVC](https://img.shields.io/badge/ASP.NET-MVC%205-green)
![Web API](https://img.shields.io/badge/Web%20API-2.0-orange)
![SQL Server](https://img.shields.io/badge/SQL%20Server-2018+-red)

## Overview

Employee Directory is a full-featured web application demonstrating both traditional MVC web pages and a RESTful API. The application provides comprehensive employee management with a modern, responsive Bootstrap 5 interface.

## Features

### Web Application (MVC)
- **Dashboard** - Overview with statistics and quick actions
- **Employee List** - Searchable, filterable employee table
- **CRUD Operations** - Create, view, edit, and delete employees
- **Department Filtering** - Filter employees by department
- **Responsive Design** - Mobile-friendly Bootstrap 5 interface

### REST API
- **Full CRUD Endpoints** - Complete API for programmatic access
- **Search & Filter** - Query employees by name, email, or department
- **Statistics Endpoint** - Get summary statistics
- **JSON Responses** - Consistent, standardised response format
- **Error Handling** - Proper HTTP status codes and error messages

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| GET | `/api/employees` | Get all employees |
| GET | `/api/employees/{id}` | Get employee by ID |
| GET | `/api/employees/search?term=x&departmentId=y` | Search employees |
| GET | `/api/employees/stats` | Get statistics |
| POST | `/api/employees` | Create new employee |
| PUT | `/api/employees/{id}` | Update employee |
| DELETE | `/api/employees/{id}` | Delete employee |
| GET | `/api/departments` | Get all departments |

### Example API Response

```json
{
    "success": true,
    "message": "Employees retrieved successfully",
    "data": [
        {
            "employeeId": 1,
            "firstName": "James",
            "lastName": "Wilson",
            "email": "james.wilson@company.com",
            "phone": "+44 20 7123 4567",
            "jobTitle": "Senior Software Engineer",
            "departmentId": 1,
            "departmentName": "Engineering",
            "hireDate": "2021-03-15",
            "salary": 65000
        }
    ],
    "totalCount": 10
}
```

## Technologies Used

| Technology | Purpose |
|------------|---------|
| C# | Primary programming language |
| .NET Framework 4.8 | Application framework |
| ASP.NET MVC 5 | Web application framework |
| ASP.NET Web API 2 | RESTful API framework |
| MS SQL Server 2018+ | Database management |
| ADO.NET | Database connectivity |
| Bootstrap 5 | Frontend CSS framework |
| Razor Views | Server-side templating |

## Architecture

The application follows a clean, layered architecture:

```
EmployeeDirectory/
├── App_Start/              # Route configuration
│   ├── RouteConfig.cs      # MVC routes
│   └── WebApiConfig.cs     # Web API routes
├── Controllers/
│   ├── HomeController.cs   # Dashboard MVC controller
│   ├── EmployeesController.cs  # Employee MVC controller
│   └── Api/
│       ├── EmployeesApiController.cs   # REST API
│       └── DepartmentsApiController.cs # REST API
├── Models/
│   ├── Employee.cs         # Employee entity
│   ├── Department.cs       # Department entity
│   └── ApiResponse.cs      # Standardised API response
├── Data/
│   └── EmployeeRepository.cs   # Data access layer
├── Views/
│   ├── Shared/_Layout.cshtml   # Master layout
│   ├── Home/                   # Dashboard views
│   └── Employees/              # Employee CRUD views
├── Content/
│   └── site.css            # Custom styles
├── Scripts/
│   └── site.js             # Client-side JS
└── Database/
    └── SetupDatabase.sql   # SQL setup script
```

## Prerequisites

Before running this application, ensure you have:

1. **Visual Studio 2019/2022** with ASP.NET and web development workload
2. **SQL Server 2018+** (Express, Developer, or Standard edition)
3. **SQL Server Management Studio** (SSMS) - recommended
4. **.NET Framework 4.8** Developer Pack

## Installation & Setup

### Step 1: Set Up the Database

1. Open **SQL Server Management Studio**
2. Connect to your SQL Server instance
3. Open the file `Database/SetupDatabase.sql`
4. Execute the script (press F5 or click Execute)

This creates:
- The `EmployeeDirectoryDB` database
- `Employees` and `Departments` tables
- Stored procedures for all operations
- Sample data for testing

### Step 2: Configure Connection String

1. Open `Web.config`
2. Update the connection string to match your SQL Server setup:

```xml
<!-- For SQL Server Express (default) -->
<add name="EmployeeDirectoryDB" 
     connectionString="Data Source=.\SQLEXPRESS;Initial Catalog=EmployeeDirectoryDB;Integrated Security=True" />

<!-- For named instance -->
<add name="EmployeeDirectoryDB" 
     connectionString="Data Source=YOUR_SERVER_NAME;Initial Catalog=EmployeeDirectoryDB;Integrated Security=True" />
```

### Step 3: Restore NuGet Packages

In Visual Studio:
1. Right-click the solution
2. Select "Restore NuGet Packages"

Or via Package Manager Console:
```
Update-Package -reinstall
```

### Step 4: Build and Run

1. Open `EmployeeDirectory.csproj` in Visual Studio
2. Build the solution (Ctrl+Shift+B)
3. Press F5 to run with IIS Express

The application will open in your browser at `http://localhost:xxxxx/`

## Usage Guide

### Web Interface
- **Dashboard**: View statistics and recent employees
- **Employees**: Search, filter, and manage employees
- **Add Employee**: Click the "Add Employee" button
- **Edit/Delete**: Use the action buttons on each row

### REST API
Test the API using Postman, curl, or the browser:

```bash
# Get all employees
curl http://localhost:xxxxx/api/employees

# Get employee by ID
curl http://localhost:xxxxx/api/employees/1

# Search employees
curl "http://localhost:xxxxx/api/employees/search?term=engineer"

# Create employee (POST)
curl -X POST http://localhost:xxxxx/api/employees \
  -H "Content-Type: application/json" \
  -d '{"firstName":"John","lastName":"Doe","email":"john@example.com","jobTitle":"Developer","departmentId":1,"hireDate":"2024-01-15"}'
```

## Code Highlights

### RESTful API Design
Proper HTTP methods and status codes:
```csharp
[HttpGet]
[Route("{id:int}")]
public IHttpActionResult GetById(int id)
{
    var employee = _repository.GetEmployeeById(id);
    if (employee == null)
        return NotFound();
    return Ok(ApiResponse<Employee>.SuccessResponse(employee));
}
```

### Standardised API Responses
Consistent JSON format for all endpoints:
```csharp
public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public T Data { get; set; }
    public int? TotalCount { get; set; }
}
```

### Secure Data Access
Parameterised queries and stored procedures:
```csharp
command.Parameters.AddWithValue("@FirstName", employee.FirstName);
command.Parameters.AddWithValue("@Email", employee.Email);
```

### Model Validation
Data annotations for automatic validation:
```csharp
[Required(ErrorMessage = "Email is required")]
[EmailAddress(ErrorMessage = "Invalid email address")]
public string Email { get; set; }
```

## CV Talking Points

When discussing this project in interviews or on your CV:

### Technical Skills Demonstrated
- **ASP.NET MVC 5** - Full web application with Razor views
- **ASP.NET Web API 2** - RESTful API design and implementation
- **C# / .NET Framework 4.8** - Server-side development
- **MS SQL Server** - Database design, stored procedures
- **ADO.NET** - Direct database connectivity
- **Bootstrap 5** - Responsive frontend design
- **JavaScript** - Client-side interactivity

### Problem-Solving Examples
- Designed a consistent API response format for maintainability
- Implemented search functionality with multiple filter parameters
- Created reusable repository pattern for data access
- Built responsive UI that works on all device sizes

### Enterprise Practices
- RESTful API design following industry standards
- Separation of concerns (MVC + API in same project)
- Input validation at both client and server levels
- Proper HTTP status codes for API responses
- Stored procedures for security and performance

### Architecture Decisions
- Repository pattern for testability
- Attribute routing for clean API URLs
- ViewModels for type-safe views
- Centralised error handling

## Future Enhancements

Potential improvements for this project:

- [ ] Authentication and authorisation (JWT tokens)
- [ ] Pagination for large datasets
- [ ] Unit tests with mocking
- [ ] Swagger/OpenAPI documentation
- [ ] Export to Excel/PDF
- [ ] Audit logging

## Licence

This project is for portfolio/demonstration purposes.

## Author

Salma Bocus
- LinkedIn: [linkedin.com/in/salma-bocus](https://linkedin.com/in/salma-bocus)
- GitHub: [github.com/salmabytesyou](https://github.com/salmabytesyou)
