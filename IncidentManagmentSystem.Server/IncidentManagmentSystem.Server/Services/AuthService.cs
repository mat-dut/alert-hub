using IncidentManagmentSystem.Server.DTOs.Auth;
using IncidentManagmentSystem.Server.Interfaces;
using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;
using Microsoft.AspNetCore.Identity;

namespace IncidentManagmentSystem.Server.Services;

public class AuthService : IAuthService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public AuthService(UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<AuthResultDto> RegisterAsync(RegisterDto registerDto)
    {
        var existingUser = await _userManager.FindByEmailAsync(registerDto.Email);
        if (existingUser != null)
        {
            return AuthResultDto.Failure("Użytkownik z tym adresem email już istnieje");
        }

        var user = new User
        {
            UserName = registerDto.Email,
            Email = registerDto.Email,
            FirstName = registerDto.FirstName,
            LastName = registerDto.LastName,
            Department = registerDto.Department,
            Role = UserRole.User,
            CreatedAt = DateTime.UtcNow,
            IsActive = true
        };

        var result = await _userManager.CreateAsync(user, registerDto.Password);

        if (!result.Succeeded)
        {
            var errors = string.Join(", ", result.Errors.Select(e => e.Description));
            return AuthResultDto.Failure(errors);
        }

        await _signInManager.SignInAsync(user, isPersistent: false);

        return AuthResultDto.Success(user.Id, user.Email!, user.FirstName, user.LastName);
    }

    public async Task<AuthResultDto> LoginAsync(LoginDto loginDto)
    {
        var user = await _userManager.FindByEmailAsync(loginDto.Email);
        if (user == null)
        {
            return AuthResultDto.Failure("Nieprawidłowy email lub hasło");
        }

        if (!user.IsActive)
        {
            return AuthResultDto.Failure("Konto użytkownika jest nieaktywne");
        }

        var result = await _signInManager.PasswordSignInAsync(
            user,
            loginDto.Password,
            loginDto.RememberMe,
            lockoutOnFailure: false);

        if (!result.Succeeded)
        {
            return AuthResultDto.Failure("Nieprawidłowy email lub hasło");
        }

        user.LastLoginAt = DateTime.UtcNow;
        await _userManager.UpdateAsync(user);

        return AuthResultDto.Success(user.Id, user.Email!, user.FirstName, user.LastName);
    }

    public async Task LogoutAsync()
    {
        await _signInManager.SignOutAsync();
    }
}
