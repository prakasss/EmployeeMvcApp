# EmployeeMvcApp

A simple **ASP.NET Core MVC** application for managing employee records with full CRUD (Create, Read, Update, Delete) operations.

## Features

- ✅ Create new employees
- ✅ View all employees in a list
- ✅ Edit employee details
- ✅ Delete employees
- ✅ SQL Server database integration with Entity Framework Core
- ✅ Bootstrap UI for responsive design

## Tech Stack

- **Framework**: ASP.NET Core 9.0
- **ORM**: Entity Framework Core 7.0+
- **Database**: SQL Server (LocalDB / SQL Express)
- **UI**: Bootstrap 5
- **Language**: C#

## Prerequisites

- [.NET 9.0 SDK](https://dotnet.microsoft.com/download)
- [SQL Server Express](https://www.microsoft.com/en-us/sql-server/sql-server-express) or LocalDB
- Visual Studio Code or Visual Studio

## Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/prakasss/EmployeeMvcApp.git
   cd EmployeeMvcApp

   2. Restore dependencies
   dotnet restore
   Update the database connection string (if needed)

3.Open appsettings.json
Update ConnectionStrings.DefaultConnection to match your SQL Server instance
4.Apply migrations
dotnet ef database update
5.Run the application

dotnet run

6.Project Structure
EmployeeMvcApp/
├── Controllers/          # MVC Controllers (EmployeeController)
├── Models/              # Data models (Employee, DbContext)
├── Views/               # Razor views (Index, Create, Edit, Delete)
├── Migrations/          # EF Core migrations
├── [appsettings.json](http://_vscodecontentref_/0)     # Configuration (DB connection string)
└── [Program.cs](http://_vscodecontentref_/1)           # App startup configuration


7.Database Schema
The Employee table includes:

Id (int, PK)
Name (string, required)
Department (string, required)
Salary (decimal)
JoiningDate (DateTime)
Usage
View Employees: Navigate to /Employee/Index
Add Employee: Click "Add Employee" button or go to /Employee/Create
Edit Employee: Click "Edit" on any employee row
Delete Employee: Click "Delete" and confirm
Common Commands
# Add a migration
dotnet ef migrations add MigrationName

# Update database
dotnet ef database update

# Remove last migration
dotnet ef migrations remove

# Drop database
dotnet ef database drop

8 Troubleshooting
Connection string error: Verify SQL Server is running and the connection string in appsettings.json is correct.
Migration error: Run dotnet ef database drop and dotnet ef database update to reset.
Port already in use: Change the port in launchSettings.json under applicationUrl.


```powershell
git add README.md
git commit -m "Add README documentation"
git push origin main
