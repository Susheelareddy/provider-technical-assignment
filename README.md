# Susheela Assessment - Provider & License Management System

> **End-to-End Clean Architecture Implementation**

## 📋 Project Overview

A comprehensive .NET 8 solution demonstrating clean architecture principles with:
- **Domain Layer** - Core business entities and interfaces
- **Application Layer** - Services, DTOs, and use cases
- **Infrastructure Layer** - EF Core, SQLite, Repository implementations
- **Web Layer** - ASP.NET MVC controllers and JSON API endpoints
- **React Dashboard** - Data visualization and analytics

---

## 🏗️ Architecture

```
Domain (Core)
    ├── Entities
    ├── Interfaces
    └── Business Rules

    ↓

Application (Services)
    ├── Services
    ├── DTOs
    └── Use Cases

    ↓

Infrastructure (Data Access)
    ├── DbContext
    ├── Repositories
    └── EF Core + SQLite

    ↓

Web (Presentation)
    ├── MVC Controllers
    ├── API Controllers
    └── Razor Views
```

---

## 🗄️ Database Schema

### Provider Table
| Column | Type | Notes |
|--------|------|-------|
| ProviderId | int (PK) | Auto-increment |
| ProviderName | string | Required, indexed |
| County | string | Required |
| Status | string | Active/Inactive/Pending |
| CreatedDate | DateTime | Auto-set |
| IsDeleted | bool | Soft delete flag |
| DeletedDate | DateTime? | Soft delete timestamp |

### License Table
| Column | Type | Notes |
|--------|------|-------|
| LicenseId | int (PK) | Auto-increment |
| ProviderId | int (FK) | References Provider |
| LicenseNumber | string | Required, unique per provider |
| LicenseStatus | string | Active/Expired/Suspended |
| ExpirationDate | DateTime | Required |
| CreatedDate | DateTime | Auto-set |
| IsDeleted | bool | Soft delete flag |
| DeletedDate | DateTime? | Soft delete timestamp |

---

## 🛡️ Key Features

### ✅ Soft Delete Implementation
- Intercepts `DbContext.SaveChanges()` to implement logical deletion
- Preserves audit trail (IsDeleted, DeletedDate)
- All queries automatically filter out deleted records
- Example:
```csharp
var providers = await _context.Providers
    .Where(p => !p.IsDeleted)
    .ToListAsync();
```

### ✅ Dependency Injection
- Services and repositories registered in `Program.cs`
- Loose coupling, easy to test
- Interface-based design

### ✅ Validation & Error Handling
- DTO validation in services
- Meaningful exception messages
- Try-catch with logging in controllers

### ✅ Logging
- Built-in .NET logging
- Debug/Release configurations

---

## 🚀 Getting Started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 or VS Code
- SQLite (included with .NET)

### Local Setup

1. **Restore dependencies:**
   ```bash
   cd c:\Projects\SusheelaAssessment
   dotnet restore
   ```

2. **Build solution:**
   ```bash
   dotnet build
   ```

3. **Run Web project:**
   ```bash
   dotnet run --project src/Web
   ```
   - MVC App: `http://localhost:5000`
   - API: `http://localhost:5000/api/providers`

4. **Run tests:**
   ```bash
   dotnet test
   ```

5. **Run tests with coverage:**
   ```bash
   dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov
   ```

---

## 📊 API Endpoints

### Providers
- `GET /api/providers` - Get all providers
- `GET /api/providers/active` - Get active providers
- `GET /api/providers/{id}` - Get provider by ID
- `POST /api/providers` - Create provider
- `PUT /api/providers/{id}` - Update provider
- `DELETE /api/providers/{id}` - Delete provider

### Licenses
- `GET /api/licenses` - Get all licenses
- `GET /api/licenses/active` - Get active licenses
- `GET /api/licenses/expired` - Get expired licenses
- `GET /api/licenses/provider/{providerId}` - Get licenses by provider
- `GET /api/licenses/{id}` - Get license by ID
- `POST /api/licenses` - Create license
- `PUT /api/licenses/{id}` - Update license
- `DELETE /api/licenses/{id}` - Delete license

---

## 🧪 Testing Strategy

### Test Layers
- **Domain Tests** - Entity business rules
- **Application Tests** - Service logic with mocked repos
- **Infrastructure Tests** - Repository queries with in-memory SQLite
- **Web Tests** - Controller integration tests

### Running Tests
```bash
# Run all tests
dotnet test

# Run specific test project
dotnet test tests/Domain.Tests/Domain.Tests.csproj

# Run with coverage
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=lcov
```

---

## 📁 Project Structure

```
SusheelaAssessment/
├── src/
│   ├── Domain/
│   │   ├── Entities/
│   │   │   ├── BaseEntity.cs
│   │   │   ├── Provider.cs
│   │   │   └── License.cs
│   │   ├── Interfaces/
│   │   │   ├── IProviderRepository.cs
│   │   │   └── ILicenseRepository.cs
│   │   └── Domain.csproj
│   ├── Application/
│   │   ├── DTOs/
│   │   ├── Services/
│   │   │   ├── IProviderService.cs
│   │   │   ├── ProviderService.cs
│   │   │   ├── ILicenseService.cs
│   │   │   └── LicenseService.cs
│   │   └── Application.csproj
│   ├── Infrastructure/
│   │   ├── Persistence/
│   │   │   └── AppDbContext.cs
│   │   ├── Repositories/
│   │   │   ├── ProviderRepository.cs
│   │   │   └── LicenseRepository.cs
│   │   └── Infrastructure.csproj
│   └── Web/
│       ├── Controllers/
│       ├── Views/
│       ├── Program.cs
│       ├── appsettings.json
│       └── Web.csproj
├── tests/
│   ├── Domain.Tests/
│   ├── Application.Tests/
│   ├── Infrastructure.Tests/
│   └── Web.Tests/
├── .github/workflows/
│   └── ci.yml
└── SusheelaAssessment.sln
```

---

## 🔧 Configuration

### Connection Strings
- **Production** (`appsettings.json`): SQLite file database
- **Development** (`appsettings.Development.json`): In-memory SQLite

### Database Initialization
Automatic on application startup via `db.Database.EnsureCreated()` in `Program.cs`

---

## 🎯 Next Steps

### Phase 2: Database & EF Core Migrations
- Create detailed migrations
- Add seed data
- Performance indexing

### Phase 3: Business Logic Implementation
- Service validation enhancement
- Custom exceptions
- Result patterns

### Phase 4-5: UI & API Enhancement
- Razor view templates
- API response formatting
- Swagger/OpenAPI documentation

### Phase 6: Testing & Coverage
- Comprehensive unit tests
- Integration tests
- Coverage reports

### Phase 7: React Dashboard
- Chart.js integration
- Real-time data updates
- Analytics views

### Phase 8: DevOps
- GitHub Actions CI workflow
- Docker containerization
- Deployment guide

---

## 📝 Notes

- **Soft Delete**: All entities inherit from `BaseEntity` with soft delete flags
- **Audit Trail**: CreatedDate is tracked automatically
- **Validation**: Input validation occurs at the service layer
- **Error Handling**: All controllers include try-catch blocks with logging
- **Async/Await**: All data access is asynchronous

---

## 📄 License

Assessment project - Susheela Implementation

---

**Status**: ✅ Phase 1 Complete - Project Setup & Infrastructure

Last Updated: 2026-06-15
