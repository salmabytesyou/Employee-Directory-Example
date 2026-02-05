-- ============================================
-- Employee Directory Database Setup Script
-- Run this script in SQL Server Management Studio
-- ============================================

-- Create the database
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'EmployeeDirectoryDB')
BEGIN
    CREATE DATABASE EmployeeDirectoryDB;
END
GO

USE EmployeeDirectoryDB;
GO

-- Create Departments table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Departments')
BEGIN
    CREATE TABLE Departments (
        DepartmentId INT IDENTITY(1,1) PRIMARY KEY,
        DepartmentName NVARCHAR(100) NOT NULL,
        Description NVARCHAR(500) NULL,
        CreatedDate DATETIME DEFAULT GETDATE(),
        IsActive BIT DEFAULT 1
    );
END
GO

-- Create Employees table
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Employees')
BEGIN
    CREATE TABLE Employees (
        EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
        FirstName NVARCHAR(100) NOT NULL,
        LastName NVARCHAR(100) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        Phone NVARCHAR(20) NULL,
        JobTitle NVARCHAR(150) NOT NULL,
        DepartmentId INT FOREIGN KEY REFERENCES Departments(DepartmentId),
        HireDate DATE NOT NULL,
        Salary DECIMAL(10,2) NULL,
        IsActive BIT DEFAULT 1,
        CreatedDate DATETIME DEFAULT GETDATE(),
        ModifiedDate DATETIME DEFAULT GETDATE()
    );
END
GO

-- Create indexes for better performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Employees_DepartmentId')
BEGIN
    CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
END
GO

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Employees_Email')
BEGIN
    CREATE UNIQUE INDEX IX_Employees_Email ON Employees(Email) WHERE IsActive = 1;
END
GO

-- Insert sample departments
IF NOT EXISTS (SELECT * FROM Departments)
BEGIN
    INSERT INTO Departments (DepartmentName, Description) VALUES
    ('Engineering', 'Software development and technical teams'),
    ('Human Resources', 'Employee relations and recruitment'),
    ('Finance', 'Accounting and financial planning'),
    ('Marketing', 'Brand management and communications'),
    ('Operations', 'Business operations and logistics'),
    ('Sales', 'Sales and business development');
END
GO

-- Insert sample employees
IF NOT EXISTS (SELECT * FROM Employees)
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Phone, JobTitle, DepartmentId, HireDate, Salary) VALUES
    ('James', 'Wilson', 'james.wilson@company.com', '+44 20 7123 4567', 'Senior Software Engineer', 1, '2021-03-15', 65000),
    ('Emma', 'Thompson', 'emma.thompson@company.com', '+44 20 7123 4568', 'HR Manager', 2, '2019-06-01', 55000),
    ('Oliver', 'Brown', 'oliver.brown@company.com', '+44 20 7123 4569', 'Financial Analyst', 3, '2022-01-10', 48000),
    ('Sophie', 'Davies', 'sophie.davies@company.com', '+44 20 7123 4570', 'Marketing Coordinator', 4, '2023-02-20', 38000),
    ('William', 'Taylor', 'william.taylor@company.com', '+44 20 7123 4571', 'Operations Manager', 5, '2020-09-05', 52000),
    ('Charlotte', 'Evans', 'charlotte.evans@company.com', '+44 20 7123 4572', 'Sales Representative', 6, '2022-07-12', 42000),
    ('Harry', 'Roberts', 'harry.roberts@company.com', '+44 20 7123 4573', 'Junior Developer', 1, '2023-09-01', 35000),
    ('Amelia', 'Johnson', 'amelia.johnson@company.com', '+44 20 7123 4574', 'HR Assistant', 2, '2023-05-15', 28000),
    ('George', 'Williams', 'george.williams@company.com', '+44 20 7123 4575', 'Lead Developer', 1, '2018-11-20', 75000),
    ('Isabella', 'Jones', 'isabella.jones@company.com', '+44 20 7123 4576', 'Marketing Manager', 4, '2020-04-01', 58000);
END
GO

-- Stored Procedures

-- Get all employees with department names
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllEmployees')
    DROP PROCEDURE sp_GetAllEmployees;
GO

CREATE PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.JobTitle,
        e.DepartmentId,
        d.DepartmentName,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    WHERE e.IsActive = 1
    ORDER BY e.LastName, e.FirstName;
END
GO

-- Get employee by ID
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetEmployeeById')
    DROP PROCEDURE sp_GetEmployeeById;
GO

CREATE PROCEDURE sp_GetEmployeeById
    @EmployeeId INT
AS
BEGIN
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.JobTitle,
        e.DepartmentId,
        d.DepartmentName,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    WHERE e.EmployeeId = @EmployeeId AND e.IsActive = 1;
END
GO

-- Search employees
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_SearchEmployees')
    DROP PROCEDURE sp_SearchEmployees;
GO

CREATE PROCEDURE sp_SearchEmployees
    @SearchTerm NVARCHAR(200) = NULL,
    @DepartmentId INT = NULL
AS
BEGIN
    SELECT 
        e.EmployeeId,
        e.FirstName,
        e.LastName,
        e.Email,
        e.Phone,
        e.JobTitle,
        e.DepartmentId,
        d.DepartmentName,
        e.HireDate,
        e.Salary,
        e.IsActive,
        e.CreatedDate,
        e.ModifiedDate
    FROM Employees e
    LEFT JOIN Departments d ON e.DepartmentId = d.DepartmentId
    WHERE e.IsActive = 1
        AND (@SearchTerm IS NULL 
            OR e.FirstName LIKE '%' + @SearchTerm + '%' 
            OR e.LastName LIKE '%' + @SearchTerm + '%'
            OR e.Email LIKE '%' + @SearchTerm + '%'
            OR e.JobTitle LIKE '%' + @SearchTerm + '%')
        AND (@DepartmentId IS NULL OR e.DepartmentId = @DepartmentId)
    ORDER BY e.LastName, e.FirstName;
END
GO

-- Add new employee
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_AddEmployee')
    DROP PROCEDURE sp_AddEmployee;
GO

CREATE PROCEDURE sp_AddEmployee
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(200),
    @Phone NVARCHAR(20) = NULL,
    @JobTitle NVARCHAR(150),
    @DepartmentId INT,
    @HireDate DATE,
    @Salary DECIMAL(10,2) = NULL
AS
BEGIN
    INSERT INTO Employees (FirstName, LastName, Email, Phone, JobTitle, DepartmentId, HireDate, Salary)
    VALUES (@FirstName, @LastName, @Email, @Phone, @JobTitle, @DepartmentId, @HireDate, @Salary);
    
    SELECT SCOPE_IDENTITY() AS NewEmployeeId;
END
GO

-- Update employee
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_UpdateEmployee')
    DROP PROCEDURE sp_UpdateEmployee;
GO

CREATE PROCEDURE sp_UpdateEmployee
    @EmployeeId INT,
    @FirstName NVARCHAR(100),
    @LastName NVARCHAR(100),
    @Email NVARCHAR(200),
    @Phone NVARCHAR(20) = NULL,
    @JobTitle NVARCHAR(150),
    @DepartmentId INT,
    @HireDate DATE,
    @Salary DECIMAL(10,2) = NULL
AS
BEGIN
    UPDATE Employees
    SET FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Phone = @Phone,
        JobTitle = @JobTitle,
        DepartmentId = @DepartmentId,
        HireDate = @HireDate,
        Salary = @Salary,
        ModifiedDate = GETDATE()
    WHERE EmployeeId = @EmployeeId;
END
GO

-- Delete employee (soft delete)
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_DeleteEmployee')
    DROP PROCEDURE sp_DeleteEmployee;
GO

CREATE PROCEDURE sp_DeleteEmployee
    @EmployeeId INT
AS
BEGIN
    UPDATE Employees
    SET IsActive = 0,
        ModifiedDate = GETDATE()
    WHERE EmployeeId = @EmployeeId;
END
GO

-- Get all departments
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetAllDepartments')
    DROP PROCEDURE sp_GetAllDepartments;
GO

CREATE PROCEDURE sp_GetAllDepartments
AS
BEGIN
    SELECT DepartmentId, DepartmentName, Description, CreatedDate, IsActive
    FROM Departments
    WHERE IsActive = 1
    ORDER BY DepartmentName;
END
GO

-- Get employee statistics
IF EXISTS (SELECT * FROM sys.procedures WHERE name = 'sp_GetEmployeeStatistics')
    DROP PROCEDURE sp_GetEmployeeStatistics;
GO

CREATE PROCEDURE sp_GetEmployeeStatistics
AS
BEGIN
    SELECT 
        (SELECT COUNT(*) FROM Employees WHERE IsActive = 1) AS TotalEmployees,
        (SELECT COUNT(DISTINCT DepartmentId) FROM Employees WHERE IsActive = 1) AS ActiveDepartments,
        (SELECT COUNT(*) FROM Employees WHERE IsActive = 1 AND HireDate >= DATEADD(MONTH, -3, GETDATE())) AS NewHires,
        (SELECT AVG(Salary) FROM Employees WHERE IsActive = 1 AND Salary IS NOT NULL) AS AverageSalary;
END
GO

PRINT 'Employee Directory database setup completed successfully!';
GO
