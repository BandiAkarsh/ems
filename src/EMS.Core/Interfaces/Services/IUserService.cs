using EMS.Core.DTOs;

namespace EMS.Core.Interfaces.Services;

public interface IUserService
{
    Task<IEnumerable<UserDto>> GetAllAsync();
    Task<UserDto?> GetByIdAsync(int id);
    Task<UserDto> CreateAsync(CreateUserDto dto);
    Task<UserDto> UpdateAsync(UpdateUserDto dto);
    Task<bool> DeleteAsync(int id);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
    Task<bool> ChangePasswordAsync(int userId, string oldPassword, string newPassword);
    Task<UserDto?> GetByUsernameAsync(string username);
}