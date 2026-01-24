using IncidentManagmentSystem.Server.DTOs.Auth;

namespace IncidentManagmentSystem.Server.Services;

public interface IAuthService
{
    Task<AuthResultDto> RegisterAsync(RegisterDto registerDto);
    Task<AuthResultDto> LoginAsync(LoginDto loginDto);
    Task LogoutAsync();
}
