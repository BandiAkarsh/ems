using System.Text;
using System.Text.Json;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using EMS.Core.DTOs;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;
using EMS.Core.Services;
using EMS.Core.Validators;
using EMS.Infrastructure;
using EMS.Infrastructure.Data;
using EMS.Infrastructure.Repositories;

// Load .env file for development
DotNetEnv.Env.Load();

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Debug()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.EntityFrameworkCore", LogEventLevel.Warning)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/ems-.log",
        rollingInterval: RollingInterval.Day,
        retainedFileCountLimit: 7,
        outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

// Add services
builder.Services.AddControllers();

// Add FluentValidation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateUserValidator>();

// Add Rate Limiting for security (basic implementation)
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

// Configure JWT Authentication
// JWT_KEY must be set via environment variable - fail fast if missing in production
var isProduction = !builder.Environment.IsDevelopment();
var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") 
    ?? builder.Configuration["Jwt:Key"];

if (string.IsNullOrEmpty(jwtKey))
{
    if (isProduction)
        throw new InvalidOperationException("JWT_KEY environment variable is required in production");
    
    // Development fallback - DO NOT use in production
    jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") ?? throw new InvalidOperationException("JWT_KEY environment variable is required");
}

var jwtIssuer = builder.Configuration["Jwt:Issuer"] ?? "EMSApp";
var jwtAudience = builder.Configuration["Jwt:Audience"] ?? "EMSUsers";

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = jwtIssuer,
            ValidAudience = jwtAudience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });

builder.Services.AddAuthorization();

// Configure CORS - Restrict to specific origins for security
var allowedOrigins = Environment.GetEnvironmentVariable("ALLOWED_ORIGINS") ?? "http://localhost:4200,http://localhost:5000";
var origins = allowedOrigins.Split(',', StringSplitOptions.RemoveEmptyEntries);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowedOrigins", policy =>
    {
        policy.WithOrigins(origins)
             .AllowAnyMethod()
             .AllowAnyHeader()
             .AllowCredentials();
    });
});

// Configure SQL Server - require DB_CONNECTION_STRING environment variable
var connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION_STRING")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

if (string.IsNullOrEmpty(connectionString))
{
    if (isProduction)
        throw new InvalidOperationException("DB_CONNECTION_STRING environment variable is required in production");
    
    throw new InvalidOperationException("DB_CONNECTION_STRING environment variable is required");
}

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));

// Register Repositories
builder.Services.AddScoped(typeof(EMS.Core.Interfaces.Repositories.IRepository<>), typeof(EMS.Infrastructure.Repositories.Repository<>));
builder.Services.AddScoped<EMS.Core.Interfaces.Repositories.IEmployeeRepository, EMS.Infrastructure.Repositories.EmployeeRepository>();
builder.Services.AddScoped<EMS.Core.Interfaces.Repositories.IDepartmentRepository, EMS.Infrastructure.Repositories.DepartmentRepository>();
builder.Services.AddScoped<EMS.Core.Interfaces.Repositories.IUserRepository, EMS.Infrastructure.Repositories.UserRepository>();
builder.Services.AddScoped<EMS.Core.Interfaces.Repositories.ILeaveRequestRepository, EMS.Infrastructure.Repositories.LeaveRequestRepository>();
builder.Services.AddScoped<EMS.Core.Interfaces.Repositories.IAttendanceRepository, EMS.Infrastructure.Repositories.AttendanceRepository>();

// Register Services
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IDepartmentService, DepartmentService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ILeaveRequestService, LeaveRequestService>();
builder.Services.AddScoped<IAttendanceService, AttendanceService>();

var app = builder.Build();

// Add rate limiting
app.UseRateLimiter();

// Global exception handler with consistent error response
app.UseExceptionHandler(errorApp =>
{
    errorApp.Run(async context =>
    {
        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";
        
        var response = ApiResponse<object>.Error("An unexpected error occurred. Please try again later.");
        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    });
});

// Security headers middleware
app.Use(async (context, next) =>
{
    context.Response.Headers.Add("X-Content-Type-Options", "nosniff");
    context.Response.Headers.Add("X-Frame-Options", "DENY");
    context.Response.Headers.Add("X-XSS-Protection", "1; mode=block");
    context.Response.Headers.Add("Referrer-Policy", "strict-origin-when-cross-origin");
    
    // Content-Security-Policy (adjust for production)
    if (!context.Request.IsHttps)
    {
        context.Response.Headers.Add("Content-Security-Policy", "default-src 'self'; upgrade-insecure-requests");
    }
    
    await next();
});

// Add HTTPS redirection in production
if (!builder.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseCors("AllowedOrigins");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed data (only create database, don't delete existing data)
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        // Only create if not exists - preserve existing data
        dbContext.Database.EnsureCreated();
        await EMS.Infrastructure.SeedData.SeedData.SeedAsync(dbContext);
        Log.Information("Database checked and seed data applied");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while connecting to the database");
    }
}

Log.Information("Starting EMS API on http://localhost:5000");
app.Run("http://localhost:5000");