namespace IncidentManagmentSystem.Server.DTOs.Auth;

public class AuthResultDto
{
    public bool Succeeded { get; set; }
    public string? ErrorMessage { get; set; }
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public static AuthResultDto Success(int userId, string email, string firstName, string lastName)
    {
        return new AuthResultDto
        {
            Succeeded = true,
            UserId = userId,
            Email = email,
            FirstName = firstName,
            LastName = lastName
        };
    }

    public static AuthResultDto Failure(string errorMessage)
    {
        return new AuthResultDto
        {
            Succeeded = false,
            ErrorMessage = errorMessage
        };
    }
}
