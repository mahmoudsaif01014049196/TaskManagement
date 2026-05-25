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
