using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.Models;

public class IncidentUpdate
{
    public int Id { get; set; }
    public int IncidentId { get; set; }
    public Incident? Incident { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? ImagePath { get; set; }
    public IncidentStatus? OldStatus { get; set; }
    public IncidentStatus NewStatus { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
