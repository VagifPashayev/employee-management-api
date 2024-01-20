# Employee Management API

A RESTful API for managing employees and departments, built with **ASP.NET Core 6**, **Entity Framework Core**, and **PostgreSQL**.

---

## Features

- Full CRUD for employees with image upload
- Department filtering
- Search by name/surname (case-insensitive, partial match)
- Filter by salary range and department
- Sort by name or surname (ascending/descending)
- File upload with GUID-based naming stored under `wwwroot/uploads/`
- Audit fields (`CreatedAt`, `UpdatedAt`) auto-set via `SaveChangesAsync` override
- Input validation with **FluentValidation** (image type/size, age range, department existence)
- Object mapping with **AutoMapper**
- Swagger UI available in development mode

---

## Tech Stack

| | |
|---|---|
| Framework | ASP.NET Core 6 Web API |
| ORM | Entity Framework Core 6 |
| Database | PostgreSQL (Npgsql) |
| Validation | FluentValidation |
| Mapping | AutoMapper |
| Docs | Swagger / Swashbuckle |

---

## Project Structure

```
EmployeeManagement/
├── Controllers/
│   └── EmployeeController.cs      # CRUD endpoints
├── Database/
│   ├── AppDbContext.cs             # EF Core context with audit logic
│   ├── Base/
│   │   ├── BaseEntity.cs
│   │   └── IAuditable.cs
│   └── Models/
│       ├── Employee.cs
│       └── Department.cs
├── DTOs/
│   └── Employee/
│       ├── BaseEmployeeDto.cs
│       ├── CreateEmployeeDto.cs
│       ├── UpdateEmployeeDto.cs
│       ├── EmployeeResponseDto.cs
│       ├── MappingProfile/
│       │   └── EmployeeProfile.cs
│       └── Validations/
│           ├── BaseEmployeeDtoValidator.cs
│           ├── CreateEmployeeDtoValidator.cs
│           └── UpdateEmployeeDtoValidator.cs
├── Filters/
│   └── Employees/
│       ├── EmployeeFilters.cs      # Name/surname/salary/department filters
│       └── EmployeeSorter.cs       # Sorting by name or surname
├── Infrastructure/
│   └── AddServices.cs             # DI registration extension
├── Services/
│   ├── abstracts/IFileService.cs
│   └── Concretes/ServerFileService.cs
├── Contracts/
│   └── CustomUploadDirectories.cs
└── Migrations/
```

---

## Endpoints

| Method | Route | Description |
|--------|-------|-------------|
| `GET` | `/api/employees/{id}` | Get employee by ID |
| `GET` | `/api/employees` | Get all employees (with filters & sorting) |
| `POST` | `/api/employees` | Create employee (multipart/form-data) |
| `PUT` | `/api/employees/{id}` | Update employee (image optional) |
| `DELETE` | `/api/employees/{id}` | Delete employee and their image |

### Query Parameters for `GET /api/employees`

| Param | Type | Description |
|-------|------|-------------|
| `name` | string | Partial, case-insensitive name search |
| `surname` | string | Partial, case-insensitive surname search |
| `min_salary` | decimal | Minimum salary filter |
| `max_salary` | decimal | Maximum salary filter |
| `department_id` | int | Filter by department |
| `sort` | string | Sort field: `name` or `surname` |
| `descending` | bool | Sort direction (default: `false`) |

---

## Getting Started

### Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- PostgreSQL

### Configuration

Set your database connection string in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "sql": "Server=localhost;Port=5432;Database=employee_management;User Id=postgres;Password=your_password_here;"
  }
}
```

### Run

```bash
dotnet ef database update
dotnet run
```

Swagger UI is available at `https://localhost:{port}/swagger` in development mode.
