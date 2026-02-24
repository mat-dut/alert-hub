using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.Notification;

public class NotificationDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; }
    public DateTime CreatedAt { get; set; }
    public int? RelatedIncidentId { get; set; }
}
