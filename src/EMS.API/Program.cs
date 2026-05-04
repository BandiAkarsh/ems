using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using Serilog.Events;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;
using EMS.Core.Services;
using EMS.Infrastructure;
using EMS.Infrastructure.Data;
using EMS.Infrastructure.Repositories;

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

// Configure JWT Authentication
var jwtKey = builder.Configuration["Jwt:Key"] ?? "YourSuperSecretKeyForJwtTokenGeneration2026!";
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

// Configure CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader();
    });
});

// Configure SQL Server
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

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

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Seed data
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    try
    {
        // Drop and recreate for demo purposes
        dbContext.Database.EnsureDeleted();
        dbContext.Database.EnsureCreated();
        await EMS.Infrastructure.SeedData.SeedData.SeedAsync(dbContext);
        Log.Information("Database recreated and seed data applied");
    }
    catch (Exception ex)
    {
        Log.Error(ex, "An error occurred while connecting to the database");
    }
}

Log.Information("Starting EMS API on http://localhost:5000");
app.Run("http://localhost:5000");