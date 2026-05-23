# Task Management API

## Tech Stack
- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication + ASP.NET Identity
- Clean Architecture

## Architecture Overview
The solution is divided into 4 layers:
- **Domain** → Entities, Interfaces, Enums
- **Application** → DTOs, Service Interfaces, Wrappers
- **Infrastructure** → Repositories, Services, DbContext
- **API** → Controllers, Middleware

## Setup Instructions

### 1. Clone the repository
git clone https://github.com/yourusername/TaskManagement.git

### 2. Update Connection String
In TaskManagement.API/appsettings.json change:
Server=localhost to your SQL Server name

### 3. Apply Migrations
Open Package Manager Console and run:
Update-Database -Project TaskManagement.Infrastructure -StartupProject TaskManagement.API

### 4. Run the API
Press F5 in Visual Studio

### 5. Open Swagger
https://localhost:7018