# src-net — Backend (.NET / C#)

This folder contains the entire server-side codebase for the project, implemented as an **ASP.NET Core 9 Minimal API** following a layered Clean Architecture approach.

---

## Solution Structure

```
src-net/
├── api/
│   ├── src-net.sln                                      # Visual Studio solution file
│   ├── Directory.Build.props, *.targets, *.props       # Shared build configuration
│   ├── global.json, NuGet.config                        # SDK pinning and package sources
│   │
│   ├── Company.ProjectName/                             # Domain layer – entities & models
│   │   ├── Models/
│   │   │   ├── _BaseEntity.cs                          # Audit trail base class
│   │   │   ├── User.cs, Role.cs                        # Example entities
│   │   │   └── ...
│   │   ├── _GlobalUsings.cs                             # Solution-wide imports
│   │   └── Company.ProjectName.csproj
│   │
│   ├── Company.ProjectName.Application/                 # Business logic layer
│   │   ├── Common/
│   │   │   └── ResponseInfo.cs                          # Generic response wrapper
│   │   ├── Services/
│   │   │   └── IExampleService.cs                       # Service interface pattern
│   │   └── Company.ProjectName.Application.csproj
│   │
│   ├── Company.ProjectName.Api/                         # HTTP API layer
│   │   ├── Program.cs                                   # Minimal API composition root
│   │   └── Company.ProjectName.Api.csproj
│   │
│   └── Company.ProjectName.Tests/                       # Unit tests
│       ├── UnitTest1.cs
│       └── Company.ProjectName.Tests.csproj
│
└── console/                                             # CLI projects (optional)
```

### Project Dependency Graph

```
Company.ProjectName.Api
    └── Company.ProjectName.Application
            └── Company.ProjectName (Domain)
```

---

## Project Descriptions

### `Company.ProjectName` — Domain Layer

The innermost layer. Contains:

- **Entities / Models** — Plain C# classes representing the core business objects.
  - All entities inherit from `_BaseEntity`, which provides:
    - `Id` — auto-generated primary key
    - `CreatedBy`, `CreatedAt` — creation audit fields
    - `UpdatedBy`, `UpdatedAt` — modification audit fields
    - `Version` — optimistic concurrency counter
  
- **Constants / Config Keys** — Static configuration values and enums

- **Global Usings** (`_GlobalUsings.cs`) — Imports shared across the entire solution

**Key NuGet packages:**
- `Microsoft.EntityFrameworkCore` — ORM (if using EF Core)
- Domain-specific libraries

**When to add code here:**
- New domain entities or value objects
- Business rules that belong in entities
- Domain interfaces or abstractions

---

### `Company.ProjectName.Application` — Business Logic Layer

The middle layer. Contains:

- **Response Wrapper** — `ResponseInfo<T>` for consistent API responses
  - Carries success/failure state, messages, and typed data payloads

- **Service Interfaces** — Abstractions for business operations
  - Example: `IUserService`, `IAuthService`
  - Consumed by the API layer

- **CQRS Handlers** (optional) — Commands and queries representing use-cases
  - Organized by feature or domain entity

- **Domain Event Handlers** (optional) — React to domain events

**References:** Domain layer only; has no dependency on web frameworks

**When to add code here:**
- New business logic or workflows
- Application services and their interfaces
- DTO/mapping logic (optional; can be in API layer)
- Validation rules specific to use-cases

---

### `Company.ProjectName.Api` — HTTP API Layer

The outermost layer. Contains:

- **`Program.cs`** — Application composition root and route registrations
  - Configures services (dependency injection)
  - Maps endpoints (Minimal API routes)
  - Configures middleware

- **Endpoints** — HTTP route handlers (in Program.cs or separate endpoint classes)
  - Accept requests, delegate to Application layer, return responses

- **Middleware** — Custom request/response processing

- **OpenAPI Documentation** — Swagger UI (auto-enabled in Development)

**References:** Application layer only; should not reference Domain directly

**When to add code here:**
- New HTTP endpoints
- Request validation or transformation
- Middleware or filters
- Controller/endpoint organization

---

## Prerequisites

| Tool | Minimum Version |
|------|-----------------|
| .NET SDK | 9.0 |
| Visual Studio Code + C# Dev Kit (optional) | Latest |
| Visual Studio Community / Professional (optional) | 2022 |

---

## Getting Started

### 1. Build and Restore

```bash
# From src-net/api/
dotnet restore

dotnet build
```

### 2. Run the API

```bash
dotnet run --project Company.ProjectName.Api

# The API will be available at:
#   https://localhost:<port>  (HTTPS)
#   http://localhost:<port>   (HTTP)
# 
# OpenAPI (Swagger) UI: https://localhost:<port>/swagger
# Health check:         https://localhost:<port>/health
```

### 3. Run Tests

```bash
dotnet test
```

---

## Configuration

Sensitive settings (`appsettings.json`, `appsettings.*.json`, `secrets.json`) are **excluded from source control** (see `.gitignore`).

### Development Setup

Create a local `appsettings.Development.json` file:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Debug"
    }
  },
  "ConnectionStrings": {
    "DefaultConnection": "your-database-connection-string"
  },
  "ApiSettings": {
    "EnableSwagger": true
  }
}
```

---

## Database Migrations (if using Entity Framework Core)

```bash
# Add a new migration
dotnet ef migrations add <MigrationName> --project Company.ProjectName --startup-project Company.ProjectName.Api

# Apply pending migrations
dotnet ef database update --project Company.ProjectName --startup-project Company.ProjectName.Api
```

---

## Patterns & Best Practices

| Concern | Approach |
|---------|----------|
| **Architecture** | Layered Clean Architecture (Domain → Application → API) |
| **API Style** | ASP.NET Core Minimal API (lightweight, modern) |
| **Data Access** | Entity Framework Core (code-first, if applicable) |
| **Request/Response** | CQRS-inspired handlers returning `ResponseInfo<T>` |
| **Null Safety** | C# nullable reference types enabled |
| **Implicit Usings** | Enabled globally; extended in `_GlobalUsings.cs` |
| **Authentication** | OAuth 2.0 / OIDC (configure as needed) |

---

## Naming Conventions

| Element | Convention | Example |
|---------|-----------|---------|
| **Namespace** | `Company.ProjectName.<Layer>[.<SubFolder>]` | `Company.ProjectName.Application.Services` |
| **Class Files** | PascalCase, one public type per file | `UserService.cs` |
| **Abstract / Base Classes** | Prefixed with `_` | `_BaseEntity`, `_BaseService` |
| **Global Using Files** | Prefixed with `_` | `_GlobalUsings.cs` |
| **Interfaces** | Prefixed with `I` | `IUserService` |
| **Configuration Constants** | Static class with `const` strings | `AppSettings.MaxRetries` |
| **Entity Properties** | PascalCase, `null!` for required refs | `public string Name { get; set; } = null!;` |

---

## Adding a New Feature

### 1. Create Domain Model

```csharp
// Company.ProjectName/Models/Product.cs
public class Product : _BaseEntity
{
    public string Name { get; set; } = null!;
    public decimal Price { get; set; }
}
```

### 2. Create Service Interface

```csharp
// Company.ProjectName.Application/Services/IProductService.cs
public interface IProductService
{
    Task<ResponseInfo<ProductDto>> GetProductAsync(long id);
    Task<ResponseInfo<ProductDto>> CreateProductAsync(CreateProductRequest request);
}
```

### 3. Implement Service

```csharp
// Company.ProjectName.Application/Services/ProductService.cs
public class ProductService : IProductService { ... }
```

### 4. Register in Program.cs

```csharp
// Company.ProjectName.Api/Program.cs
builder.Services.AddScoped<IProductService, ProductService>();
```

### 5. Create Endpoint

```csharp
app.MapGet("/api/products/{id}", async (long id, IProductService service) =>
{
    var result = await service.GetProductAsync(id);
    return result.IsSuccess ? Results.Ok(result) : Results.NotFound(result);
});
```

---

## Troubleshooting

### Build Fails with "Project not found"

- Ensure you're running commands from `src-net/api/` directory
- Verify all `.csproj` files are present

### Solution file won't open in VS

- Ensure you're opening `src-net/api/src-net.sln`
- Refresh VS project cache: `File → Recent Projects → Revert`

### Database migrations fail

- Verify `appsettings.Development.json` connection string
- Check that `Company.ProjectName.Api` is set as the startup project

---

## Next Steps

- Read the [main README](../README.md) for full project context
- Explore [TEMPLATE_USAGE.md](../docs/TEMPLATE_USAGE.md) for maintainer guidance
- Build out your domain model and services
- Write unit tests in `Company.ProjectName.Tests/`
- Deploy via CI/CD workflows

---

**Happy coding!** 🚀
