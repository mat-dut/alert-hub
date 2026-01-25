using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.Incident;

public class IncidentUpdateDto
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public IncidentStatus? OldStatus { get; set; }
    public IncidentStatus NewStatus { get; set; }
    public DateTime CreatedAt { get; set; }

    public string OldStatusDisplayName => OldStatus switch
    {
        IncidentStatus.New => "Nowy",
        IncidentStatus.InProgress => "W trakcie",
        IncidentStatus.Resolved => "Rozwiązany",
        IncidentStatus.Closed => "Zamknięty",
        IncidentStatus.Rejected => "Odrzucony",
        null => "-",
        _ => OldStatus.ToString()!
    };

    public string NewStatusDisplayName => NewStatus switch
    {
        IncidentStatus.New => "Nowy",
        IncidentStatus.InProgress => "W trakcie",
        IncidentStatus.Resolved => "Rozwiązany",
        IncidentStatus.Closed => "Zamknięty",
        IncidentStatus.Rejected => "Odrzucony",
        _ => NewStatus.ToString()
    };
}
