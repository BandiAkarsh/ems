using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using EMS.Core.DTOs;
using EMS.Core.Entities;
using EMS.Core.Enums;
using EMS.Core.Interfaces.Repositories;
using EMS.Core.Interfaces.Services;
using Microsoft.IdentityModel.Tokens;

namespace EMS.Core.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IConfiguration _configuration;

    public UserService(IUserRepository repository, IConfiguration configuration)
    {
        _repository = repository;
        _configuration = configuration;
    }

    public async Task<IEnumerable<UserDto>> GetAllAsync()
    {
        var users = await _repository.GetAllAsync();
        return users.Select(MapToDto);
    }

    public async Task<UserDto?> GetByIdAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        return user == null ? null : MapToDto(user);
    }

    public async Task<UserDto> CreateAsync(CreateUserDto dto)
    {
        var allUsers = await _repository.FindAsync(u => u.Username == dto.Username);
        var existingUser = allUsers.FirstOrDefault();
        if (existingUser != null)
            throw new InvalidOperationException($"Username '{dto.Username}' already exists");

        var user = new User
        {
            Username = dto.Username,
            PasswordHash = HashPassword(dto.Password),
            Email = dto.Email,
            Role = dto.Role,
            EmployeeId = dto.EmployeeId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        var created = await _repository.CreateAsync(user);
        return MapToDto(created);
    }

    public async Task<UserDto> UpdateAsync(UpdateUserDto dto)
    {
        var user = await _repository.GetByIdAsync(dto.Id);
        if (user == null)
            throw new InvalidOperationException($"User with ID {dto.Id} not found");

        user.Username = dto.Username;
        user.Email = dto.Email;
        user.Role = dto.Role;
        user.IsActive = dto.IsActive;
        user.EmployeeId = dto.EmployeeId;
        user.UpdatedAt = DateTime.UtcNow;

        var updated = await _repository.UpdateAsync(user);
        return MapToDto(updated);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var user = await _repository.GetByIdAsync(id);
        if (user == null) return false;

        user.IsActive = false;
        user.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(user);
        return true;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var users = await _repository.FindAsync(u => u.Username == dto.Username);
        var user = users.FirstOrDefault();
        if (user == null || !VerifyPassword(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("Account is disabled");

        var token = GenerateToken(user);
        return new AuthResponseDto
        {
            Token = token,
            User = MapToDto(user)
        };
    }

    public async Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword)
    {
        var user = await _repository.GetByIdAsync(userId);
        if (user == null) return false;

        if (!VerifyPassword(oldPassword, user.PasswordHash))
            return false;

        user.PasswordHash = HashPassword(newPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(user);
        return true;
    }

    public async Task<UserDto?> GetByUsernameAsync(string username)
    {
        var users = await _repository.FindAsync(u => u.Username == username);
        var user = users.FirstOrDefault();
        return user == null ? null : MapToDto(user);
    }

    private string GenerateToken(User user)
    {
        var jwtKey = Environment.GetEnvironmentVariable("JWT_KEY") 
            ?? _configuration["Jwt:Key"];
        
        if (string.IsNullOrEmpty(jwtKey))
            throw new InvalidOperationException("JWT_KEY environment variable is required");
        
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Role, user.Role.ToString()),
            new Claim("employeeId", user.EmployeeId?.ToString() ?? "")
        };

        var token = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(int.Parse(_configuration["Jwt:ExpiryInMinutes"]!)),
            signingCredentials: credentials);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, BCrypt.Net.BCrypt.GenerateSalt(12));
    }

    private static bool VerifyPassword(string password, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(password, hash);
    }

    private static UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            Role = user.Role,
            IsActive = user.IsActive,
            EmployeeId = user.EmployeeId,
            EmployeeName = user.Employee?.FullName,
            CreatedAt = user.CreatedAt
        };
    }
}