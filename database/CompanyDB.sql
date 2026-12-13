IF DB_ID(N'CompanyDB') IS NULL
    CREATE DATABASE CompanyDB;
GO
USE CompanyDB;
GO
IF OBJECT_ID(N'dbo.Departments') IS NULL
CREATE TABLE dbo.Departments (
    Id          INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Departments PRIMARY KEY,
    Name        NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL
);
GO
IF OBJECT_ID(N'dbo.Employees') IS NULL
CREATE TABLE dbo.Employees (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Employees PRIMARY KEY,
    Name         NVARCHAR(150) NOT NULL,
    Email        NVARCHAR(256) NOT NULL CONSTRAINT UQ_Employees_Email UNIQUE,
    Salary       DECIMAL(18,2) NOT NULL CONSTRAINT CK_Employees_Salary CHECK (Salary > 0),
    DepartmentId INT NOT NULL CONSTRAINT FK_Employees_Departments REFERENCES dbo.Departments(Id)
);
GO
IF OBJECT_ID(N'dbo.Users') IS NULL
CREATE TABLE dbo.Users (
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
    Username     NVARCHAR(100) NOT NULL CONSTRAINT UQ_Users_Username UNIQUE,
    PasswordHash NVARCHAR(256) NOT NULL,
    Role         NVARCHAR(20) NOT NULL CONSTRAINT CK_Users_Role CHECK (Role IN (N'Admin', N'User'))
);
GO
IF NOT EXISTS (SELECT 1 FROM dbo.Departments)
BEGIN
    INSERT INTO dbo.Departments (Name, Description) VALUES
        (N'IT', N'Information Technology'), (N'HR', N'Human Resources');
    INSERT INTO dbo.Employees (Name, Email, Salary, DepartmentId) VALUES
        (N'Sara Hassan', N'sara@company.test', 15000, (SELECT TOP 1 Id FROM dbo.Departments WHERE Name = N'IT')),
        (N'Omar Ali', N'omar@company.test', 12000, (SELECT TOP 1 Id FROM dbo.Departments WHERE Name = N'HR'));
END
GO
-- Sample test users only. Passwords are stored as PBKDF2 hashes.
IF NOT EXISTS (SELECT 1 FROM dbo.Users)
    INSERT INTO dbo.Users (Username, PasswordHash, Role) VALUES
        (N'admin', N'AQAAAAIAAYagAAAAEA8RnuVfuAIAbJIBkOZe0gtU4rlmVuhQ5qbQLkdSCPQqsO8WZOAtIqXGJZ4JtBNjNg==', N'Admin'),
        (N'user',  N'AQAAAAIAAYagAAAAED31tIftETyJL+NmfEgQNH+Vjk8BTMuzZ/lrPCpyf41ZmqN1wnEGz6WMnHL9zgcEyg==',  N'User');
GO
