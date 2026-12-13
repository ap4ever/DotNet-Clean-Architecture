# DotNet-Clean-Architecture

A complete, working **Employee Management System** built with **.NET 10**, **ASP.NET Core Web API**, **Entity Framework Core 10**, and **Microsoft SQL Server**, demonstrating Clean Architecture principles without unnecessary abstractions or third-party mediation libraries.

## Purpose

This repository serves as an educational and portfolio reference showing how to structure a maintainable .NET application using Clean Architecture:

- Strict dependency direction pointing inward toward the Domain layer.
- Domain-driven validation inside Entities and Value Objects.
- Explicit use-case handlers in the Application layer without MediatR or AutoMapper.
- Persistence isolation using EF Core 10 Complex Types and repository implementation in Infrastructure.
- Thin Web API controllers paired with centralized `ProblemDetails` exception handling.

## Technology Stack

| Technology | Version |
|---|---|
| .NET | 10 (`net10.0`) |
| C# | Latest supported by .NET 10 |
| ASP.NET Core Web API | 10.0 |
| Entity Framework Core | 10.0.16 (`SqlServer`, `Design`) |
| Database | Microsoft SQL Server |
| API Documentation | Swashbuckle / Swagger UI (`10.3.1`) & OpenAPI |
| Dependency Injection | Built-in ASP.NET Core DI |

## Architecture Overview

The solution is organized into four layers:

1. **Domain (`EmployeeManagement.Domain`)**
   - Core enterprise logic and business rules (`Employee` entity, `PhoneNumber` value object, `DomainException`).
   - Completely independent of EF Core, ASP.NET Core, and other layers.
2. **Application (`EmployeeManagement.Application`)**
   - Use-case commands, handlers, DTOs (`EmployeeDto`), repository abstraction (`IEmployeeRepository`), and application exceptions (`NotFoundException`, `DuplicateEmailException`).
   - Orchestrates domain objects and repository calls without knowing persistence details.
3. **Infrastructure (`EmployeeManagement.Infrastructure`)**
   - EF Core `ApplicationDbContext`, entity configuration (`EmployeeConfiguration` using EF Core 10 `ComplexProperty`), `EmployeeRepository`, and database migrations.
   - Implements interfaces defined in Application.
4. **Presentation (`EmployeeManagement.API`)**
   - Composition root (`Program.cs`), thin `EmployeesController`, `GlobalExceptionMiddleware`, Swagger configuration, and `appsettings.json`.

## Solution Structure

```text
DotNet-Clean-Architecture/
├── src/
│   ├── EmployeeManagement.Domain/
│   │   ├── Entities/Employee.cs
│   │   ├── ValueObjects/PhoneNumber.cs
│   │   ├── Exceptions/DomainException.cs
│   │   └── Enums/
│   ├── EmployeeManagement.Application/
│   │   ├── Interfaces/IEmployeeRepository.cs
│   │   ├── Employees/
│   │   │   ├── DTOs/EmployeeDto.cs
│   │   │   ├── CreateEmployee/
│   │   │   ├── UpdateEmployee/
│   │   │   ├── DeleteEmployee/
│   │   │   ├── GetEmployeeById/
│   │   │   └── GetAllEmployees/
│   │   ├── Exceptions/
│   │   └── DependencyInjection.cs
│   ├── EmployeeManagement.Infrastructure/
│   │   ├── Persistence/
│   │   │   ├── ApplicationDbContext.cs
│   │   │   ├── Configurations/EmployeeConfiguration.cs
│   │   │   ├── Repositories/EmployeeRepository.cs
│   │   │   └── Migrations/
│   │   └── DependencyInjection.cs
│   └── EmployeeManagement.API/
│       ├── Controllers/EmployeesController.cs
│       ├── Middleware/GlobalExceptionMiddleware.cs
│       ├── Extensions/ApplicationBuilderExtensions.cs
│       ├── Program.cs
│       └── appsettings.json
├── DotNet-Clean-Architecture.sln
├── .gitignore
└── README.md
```

## Project Dependency Rules

```text
API ──▶ Application ──▶ Domain
 │                         ▲
 └────▶ Infrastructure ────┘
```

- **Domain**: No project references and no EF Core/ASP.NET Core packages.
- **Application**: References only **Domain** (plus `Microsoft.Extensions.DependencyInjection.Abstractions` for `AddApplication()`).
- **Infrastructure**: References **Application** and **Domain**.
- **API**: References **Application** and **Infrastructure**.

## Database Configuration

Update the `DefaultConnection` string in `src/EmployeeManagement.API/appsettings.json` (or `appsettings.Development.json` for local development) to point to your SQL Server instance. The target database name is `EmployeeManagementDb`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SQL_SERVER;Database=EmployeeManagementDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

The `Employees` table maps `Employee` and its `PhoneNumber` complex type into a single table with columns: `Id`, `Name`, `Email` (unique index), `Salary` (`decimal(18,2)`), `Age`, `CountryCode`, and `PhoneNumber`.

## EF Core Migration Commands

Install the EF Core CLI tool if not already installed:

```bash
dotnet tool install --global dotnet-ef --version 10.*
```

Create a new migration (an initial migration `InitialCreate` is already included):

```bash
dotnet ef migrations add InitialCreate --project src/EmployeeManagement.Infrastructure --startup-project src/EmployeeManagement.API --output-dir Persistence/Migrations
```

Apply migrations to your SQL Server database:

```bash
dotnet ef database update --project src/EmployeeManagement.Infrastructure --startup-project src/EmployeeManagement.API
```

## Running the Application

1. Restore and build the solution:

   ```bash
   dotnet restore DotNet-Clean-Architecture.sln
   dotnet build DotNet-Clean-Architecture.sln -c Release
   ```

2. Apply database migrations (requires a running SQL Server instance):

   ```bash
   dotnet ef database update --project src/EmployeeManagement.Infrastructure --startup-project src/EmployeeManagement.API
   ```

3. Run the API:

   ```bash
   dotnet run --project src/EmployeeManagement.API
   ```

4. Swagger UI opens automatically as the default page via `launchSettings.json` (or by navigating to `/` or `/swagger`, e.g. `https://localhost:7048/swagger` or `http://localhost:5063/swagger`).

## API Endpoints

| HTTP Method | Endpoint | Purpose | Success Status |
|---|---|---|---|
| `POST` | `/api/employees` | Create a new employee | `201 Created` |
| `GET` | `/api/employees` | Get all employees | `200 OK` |
| `GET` | `/api/employees/{id}` | Get an employee by ID | `200 OK` |
| `PUT` | `/api/employees/{id}` | Update an existing employee | `200 OK` |
| `DELETE` | `/api/employees/{id}` | Delete an employee | `204 No Content` |

Error responses return RFC 7807 `ProblemDetails` (`400 Bad Request` for domain validation failures, `404 Not Found` for missing employees, `409 Conflict` for duplicate emails, `500 Internal Server Error` for unexpected errors).

### Example Create Employee Request

`POST /api/employees`

```json
{
  "name": "Alice Johnson",
  "email": "alice.johnson@example.com",
  "salary": 85000.00,
  "age": 30,
  "countryCode": "+1",
  "phoneNumber": "555-0192"
}
```
