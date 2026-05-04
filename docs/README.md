# Employee Management System (EMS) - Documentation

## Overview

The Employee Management System (EMS) is an enterprise-level .NET 8+ application built using Clean Architecture principles. It provides comprehensive employee management capabilities including authentication, department management, leave requests, and attendance tracking.

## Architecture

The project follows **Clean Architecture** with clear separation of concerns across multiple layers:

```
EMS/
├── src/
│   ├── EMS.Core/           # Business logic layer
│   │   ├── Entities/        # Domain models
│   │   ├── DTOs/            # Data transfer objects
│   │   ├── Services/        # Business logic services
│   │   ├── Validators/      # FluentValidation validators
│   │   ├── Interfaces/      # Service and repository interfaces
│   │   └── Enums/           # Enumerations
│   │
│   ├── EMS.Infrastructure/  # Data access layer
│   │   ├── Data/            # DbContext and configurations
│   │   ├── Repositories/    # Repository implementations
│   │   └── SeedData/        # Database seeding
│   │
│   ├── EMS.API/            # REST API layer
│   │   ├── Controllers/     # API endpoints
│   │   └── Program.cs       # Application configuration
│   │
│   └── EMS.Web/            # Web UI layer (MVC)
│
└── docs/                   # Documentation
```

## Technology Stack

| Component | Technology |
|-----------|------------|
| Framework | .NET 8+ |
| Database | SQL Server |
| ORM | Entity Framework Core |
| Authentication | JWT (JSON Web Tokens) |
| Validation | FluentValidation |
| Logging | Serilog |
| Password Hashing | BCrypt |

## Key Features

### Authentication & Authorization
- JWT-based authentication
- Role-based access control (Admin, Manager, Employee)
- Secure password hashing with BCrypt
- Rate limiting for API protection

### Employee Management
- Create, read, update, delete employees
- Department assignment
- Manager hierarchy
- Email uniqueness validation

### Department Management
- Create and manage departments
- Employee count tracking
- Soft delete support

### Leave Management
- Multiple leave types (Annual, Sick, Personal, Maternity, Paternity)
- Leave request workflow (Pending -> Approved/Rejected)
- Approval tracking

### Attendance Tracking
- Clock in/out functionality
- Late arrival detection
- Overtime calculation
- Daily attendance records

## Project Structure

### EMS.Core Layer
Contains all business logic independent of infrastructure:

- **Entities**: Employee, Department, User, LeaveRequest, Attendance
- **DTOs**: Data transfer objects for API communication
- **Services**: Business logic implementation
- **Validators**: FluentValidation rules
- **Interfaces**: Contracts for services and repositories

### EMS.Infrastructure Layer
Handles data access and persistence:

- **AppDbContext**: Entity Framework DbContext
- **Repositories**: Generic and specific repository implementations
- **SeedData**: Initial data population

### EMS.API Layer
Exposes RESTful endpoints:

- **Controllers**: API endpoint handlers
- **Program.cs**: Application configuration and middleware setup

## Security Features

1. **JWT Authentication**: Token-based stateless authentication
2. **Password Hashing**: BCrypt with salt for secure storage
3. **Rate Limiting**: Prevents brute-force attacks
4. **CORS Configuration**: Restricted to specific origins
5. **Security Headers**: X-Content-Type-Options, X-Frame-Options, etc.
6. **Input Validation**: FluentValidation on all inputs

## Configuration

Configuration is managed through:
- `appsettings.json` for default values
- Environment variables for production
- `.env` file support for development

### Key Configuration Variables

| Variable | Description | Default |
|----------|-------------|---------|
| `DB_CONNECTION_STRING` | SQL Server connection string | Local development string |
| `JWT_KEY` | JWT signing key | Generated default key |
| `JWT_ISSUER` | JWT issuer | EMSApp |
| `JWT_AUDIENCE` | JWT audience | EMSUsers |
| `ALLOWED_ORIGINS` | CORS allowed origins | localhost:4200, localhost:5000 |

## Getting Started

See [SETUP.md](./SETUP.md) for detailed setup instructions.

## API Documentation

See [API.md](./API.md) for complete API endpoint reference.

## Entity Models

See [ENTITIES.md](./ENTITIES.md) for detailed entity documentation.

## Services

See [SERVICES.md](./SERVICES.md) for business logic documentation.

---

**Version**: 1.0.0  
**Last Updated**: May 2026