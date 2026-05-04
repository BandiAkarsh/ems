# Setup and Configuration Guide

This guide covers the complete setup process for the Employee Management System.

---

## Prerequisites

| Requirement | Version |
|-------------|---------|
| .NET SDK | 8.0 or higher |
| SQL Server | 2019 or higher |
| Visual Studio / VS Code | Latest |
| SQL Server Management Studio | Optional |

---

## Project Structure

```
EMS/
├── src/
│   ├── EMS.API/          # REST API project
│   ├── EMS.Core/         # Business logic
│   ├── EMS.Infrastructure/ # Data access
│   └── EMS.Web/          # Web UI (MVC)
├── docs/                 # Documentation
└── EMS.sln              # Solution file
```

---

## Database Setup

### Option 1: SQL Server (Recommended for Production)

1. **Install SQL Server**
   - Download from: https://www.microsoft.com/en-us/sql-server/sql-server-downloads
   - Install SQL Server Developer edition

2. **Create Database**
   ```sql
   CREATE DATABASE EMS_DB;
   ```

3. **Configure Connection String**
   
   Update `appsettings.json` in EMS.API:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=localhost;Database=EMS_DB;User Id=sa;Password=YourPassword;TrustServerCertificate=True;Encrypt=False"
     }
   }
   ```

### Option 2: SQL Server in Docker

```bash
# Run SQL Server container
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourStrong@Pass1" \
   -p 1433:1433 --name ems-sql \
   -d mcr.microsoft.com/mssql/server:2019-latest
```

---

## Configuration

### Environment Variables

Create a `.env` file in the EMS.API project root:

```env
# Database
DB_CONNECTION_STRING=Server=localhost;Database=EMS_DB;User Id=sa;Password=YourStrong@Pass1;TrustServerCertificate=True;Encrypt=False

# JWT Authentication
JWT_KEY=YourSuperSecretKeyForJwtTokenGeneration2026!ThisIsALongKey
JWT_ISSUER=EMSApp
JWT_AUDIENCE=EMSUsers
JWT_EXPIRY_IN_MINUTES=60

# CORS (comma-separated)
ALLOWED_ORIGINS=http://localhost:4200,http://localhost:5000
```

### appsettings.json

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft.AspNetCore": "Warning"
    }
  },
  "AllowedHosts": "*",
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=EMS_DB;User Id=sa;Password=YourStrong@Pass1;TrustServerCertificate=True;Encrypt=False"
  },
  "Jwt": {
    "Key": "YourSuperSecretKeyForJwtTokenGeneration2026!ThisIsALongKey",
    "Issuer": "EMSApp",
    "Audience": "EMSUsers",
    "ExpiryInMinutes": "60"
  }
}
```

---

## Building and Running

### Build the Project

```bash
# Navigate to solution directory
cd /home/akarsh/Projects/aspnet-or-.net/EMS

# Restore packages
dotnet restore

# Build solution
dotnet build
```

### Run the API

```bash
# Run API project
cd src/EMS.API
dotnet run
```

The API will start at: `http://localhost:5000`

### Run the Web UI (Optional)

```bash
# Run Web project
cd src/EMS.Web
dotnet run
```

The Web UI will start at: `http://localhost:5001`

---

## Database Initialization

The application automatically:
1. Creates the database if it doesn't exist (using `EnsureCreated()`)
2. Seeds initial data on first run

### Seeded Data

#### Departments
| ID | Name | Description |
|----|------|-------------|
| 1 | IT | Information Technology |
| 2 | HR | Human Resources |
| 3 | Finance | Finance and Accounting |
| 4 | Marketing | Marketing and Sales |
| 5 | Operations | Operations |

#### Employees
| ID | Name | Email | Designation | Department |
|----|------|-------|-------------|------------|
| 1 | Akarsh Bandi | akarsh@ems.com | Software Engineer | IT |
| 2 | John Smith | john@ems.com | HR Manager | HR |

#### Default Admin User
| Username | Password | Role |
|----------|----------|------|
| admin | Admin@123 | Admin |

> **Security Warning**: Change the default admin password in production!

---

## Testing the API

### Using cURL

#### 1. Login (Get Token)

```bash
curl -X POST http://localhost:5000/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{
    "username": "admin",
    "password": "Admin@123"
  }'
```

Response:
```json
{
  "success": true,
  "data": {
    "token": "eyJhbGciOiJIUzI1NiIs...",
    "user": { ... }
  }
}
```

#### 2. Get Employees (Using Token)

```bash
curl -X GET http://localhost:5000/api/employees \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

### Using Swagger

Navigate to: `http://localhost:5000/swagger`

Swagger UI provides an interactive way to test all endpoints.

---

## Security Configuration

### JWT Authentication

The API uses JWT Bearer token authentication:

```csharp
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = "EMSApp",
            ValidAudience = "EMSUsers",
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
```

### CORS Configuration

Restricted to specific origins:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins", policy =>
    {
        policy.WithOrigins("http://localhost:4200", "http://localhost:5000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials();
    });
});
```

### Rate Limiting

Basic rate limiting is enabled:

```csharp
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});
```

### Security Headers

Middleware adds security headers:

```csharp
context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
context.Response.Headers.Add("X-Frame-Options", "DENY");
context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
```

---

## Production Considerations

### 1. Change Default Credentials
- Update admin password in `SeedData.cs`
- Use strong, unique passwords

### 2. Environment Variables
- Use environment variables for sensitive data
- Never commit secrets to version control

### 3. HTTPS
- Enable HTTPS in production
- Update CORS to use HTTPS URLs

### 4. Database
- Use proper backup strategy
- Configure connection pooling
- Use SQL Server authentication or managed identity

### 5. Logging
- Review Serilog configuration
- Set appropriate log levels for production

### 6. JWT Security
- Use a strong, long key
- Consider shorter token expiry
- Implement token refresh mechanism

---

## Troubleshooting

### Database Connection Failed

```
Unable to connect to SQL Server
```

**Solutions**:
1. Verify SQL Server is running
2. Check connection string
3. Verify firewall allows connection to port 1433

### JWT Token Issues

```
401 Unauthorized
```

**Solutions**:
1. Ensure token is included in Authorization header
2. Verify token hasn't expired
3. Check JWT key matches between API and token generation

### CORS Errors

```
Access to fetch blocked by CORS policy
```

**Solutions**:
1. Add your origin to `ALLOWED_ORIGINS`
2. Check CORS configuration in Program.cs

### Port Already in Use

```
Unable to start Kestrel
```

**Solutions**:
1. Kill process using the port: `netstat -ano | findstr :5000`
2. Or change port in Program.cs

---

## Project Dependencies

### NuGet Packages

| Package | Version | Purpose |
|---------|---------|---------|
| Microsoft.AspNetCore.Authentication.JwtBearer | 8.0.x | JWT authentication |
| Microsoft.EntityFrameworkCore | 8.0.x | ORM |
| Microsoft.EntityFrameworkCore.SqlServer | 8.0.x | SQL Server provider |
| FluentValidation.AspNetCore | 11.x | Input validation |
| Serilog.AspNetCore | 8.x | Logging |
| Serilog.Sinks.File | 5.x | File logging |
| BCrypt.Net-Next | 4.x | Password hashing |
| DotNetEnv | 2.x | .env file support |

---

## Next Steps

1. **Configure your database connection**
2. **Run the application**
3. **Test the API endpoints**
4. **Change default admin password**
5. **Integrate with your frontend**

---

## Support

For issues or questions, refer to:
- [API.md](./API.md) - API documentation
- [ENTITIES.md](./ENTITIES.md) - Entity models
- [SERVICES.md](./SERVICES.md) - Business logic