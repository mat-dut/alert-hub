using System.ComponentModel.DataAnnotations;
using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.User;

public class CreateUserDto
{
    [Required(ErrorMessage = "Email jest wymagany")]
    [EmailAddress(ErrorMessage = "Nieprawidłowy format adresu email")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Hasło jest wymagane")]
    [MinLength(6, ErrorMessage = "Hasło musi mieć co najmniej 6 znaków")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Imię jest wymagane")]
    [MaxLength(100, ErrorMessage = "Imię może mieć maksymalnie 100 znaków")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nazwisko jest wymagane")]
    [MaxLength(100, ErrorMessage = "Nazwisko może mieć maksymalnie 100 znaków")]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(100, ErrorMessage = "Dział może mieć maksymalnie 100 znaków")]
    public string? Department { get; set; }

    public UserRole Role { get; set; } = UserRole.User;

    public bool IsActive { get; set; } = true;
}
