# Enterprise Employee Management System (EMS)

A production-ready ASP.NET Core 10 MVC + Web API with Clean Architecture for HR management.

## Features

- **Employee Management** - CRUD operations, search, filtering
- **Department Management** - Organization structure
- **Leave Management** - Request, approve/reject leave requests
- **Attendance Tracking** - Clock in/out, daily records
- **JWT Authentication** - Secure API access
- **Cookie Authentication** - Web UI login
- **Dashboard** - Statistics and quick actions

## Technology Stack

- .NET 10 SDK (with ASP.NET Core Runtime)
- ASP.NET Core MVC + Web API
- Entity Framework Core 10 (SQL Server)
- JWT Bearer Authentication
- FluentValidation
- Serilog Logging
- Bootstrap 5

## Project Structure (Clean Architecture)

```
EMS/
├── src/
│   ├── EMS.API/          # REST API
│   ├── EMS.Web/          # MVC Web Application
│   ├── EMS.Core/         # Business Logic, Entities, DTOs
│   ├── EMS.Infrastructure/# Data Access, Repositories
│   └── EMS.Shared/      # Shared code
```

## Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server 2022 (Docker or local)

### Setup

1. **Start SQL Server:**
```bash
docker run -e "ACCEPT_EULA=Y" -e "MSSQL_SA_PASSWORD=YourStrong@Pass1" \
  -p 1433:1433 --name sql2022 -d mcr.microsoft.com/mssql/server:2022-latest
```

2. **Create Database:**
```bash
docker exec sql2022 /opt/mssql-tools18/bin/sqlcmd -S localhost -U sa -P "YourStrong@Pass1" -C -Q "CREATE DATABASE EMS_DB;"
```

3. **Run API:**
```bash
cd src/EMS.API
dotnet run
# API at http://localhost:5000
# Swagger at http://localhost:5000/swagger
```

4. **Run Web:**
```bash
cd src/EMS.Web
dotnet run
# Web at http://localhost:5001
```

### Default Credentials

- **Username:** `admin`
- **Password:** `Admin@123`

## API Endpoints

| Method | Endpoint | Description |
|--------|----------|--------------|
| POST | `/api/auth/register` | Register user |
| POST | `/api/auth/login` | Login |
| GET/POST/PUT/DELETE | `/api/employees` | Employee CRUD |
| GET/POST/PUT/DELETE | `/api/departments` | Department CRUD |
| GET/POST/PUT/DELETE | `/api/leaverequests` | Leave Request CRUD |
| GET/POST/PUT/DELETE | `/api/attendances` | Attendance CRUD |
| PUT | `/api/attendances/clockin` | Clock In |
| PUT | `/api/attendances/clockout` | Clock Out |

## Configuration

Configuration is in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EMS_DB;User Id=sa;Password=YourStrong@Pass1;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyForJwtTokenGeneration2026!",
    "Issuer": "EMSApp",
    "Audience": "EMSUsers",
    "ExpiryInMinutes": 60
  }
}
```

## Building for Production

```bash
# Build all projects
dotnet build

# Publish API
dotnet publish src/EMS.API -c Release -o ./publish/api

# Publish Web
dotnet publish src/EMS.Web -c Release -o ./publish/web
```

## Documentation

For detailed documentation, see the [docs](./docs) folder:

- [SETUP.md](./docs/SETUP.md) - Detailed setup instructions
- [API.md](./docs/API.md) - Complete API endpoint reference
- [ENTITIES.md](./docs/ENTITIES.md) - Entity model documentation
- [SERVICES.md](./docs/SERVICES.md) - Business logic documentation

## License

MIT