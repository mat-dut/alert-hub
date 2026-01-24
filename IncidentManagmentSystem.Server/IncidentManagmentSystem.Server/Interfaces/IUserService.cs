using IncidentManagmentSystem.Server.DTOs.User;

namespace IncidentManagmentSystem.Server.Interfaces;

public interface IUserService
{
    Task<List<UserDto>> GetAllUsersAsync();
    Task<UserDto?> GetUserByIdAsync(int id);
    Task<(bool Success, string? Error)> CreateUserAsync(CreateUserDto dto);
    Task<(bool Success, string? Error)> UpdateUserAsync(UpdateUserDto dto);
    Task<(bool Success, string? Error)> DeleteUserAsync(int id);
    Task<(bool Success, string? Error)> UpdateProfileAsync(int id, UpdateProfileDto dto);
}
