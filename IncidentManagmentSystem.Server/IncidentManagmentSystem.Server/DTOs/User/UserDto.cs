using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.User;

public class UserDto
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string? Department { get; set; }
    public UserRole Role { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }

    public string FullName => $"{FirstName} {LastName}";
    public string RoleDisplayName => Role switch
    {
        UserRole.User => "Użytkownik",
        UserRole.Operator => "Operator",
        UserRole.Administrator => "Administrator",
        _ => Role.ToString()
    };
}
