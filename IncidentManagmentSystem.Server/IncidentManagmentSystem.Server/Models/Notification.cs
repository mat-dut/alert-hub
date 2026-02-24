using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.Models;

public class Notification
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? RelatedIncidentId { get; set; }
    public Incident? RelatedIncident { get; set; }
}
