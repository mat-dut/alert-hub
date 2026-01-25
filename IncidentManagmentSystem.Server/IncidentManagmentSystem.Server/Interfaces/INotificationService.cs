using IncidentManagmentSystem.Server.DTOs.Notification;
using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.Interfaces;

public interface INotificationService
{
    Task<List<NotificationDto>> GetUserNotificationsAsync(int userId, int limit = 20);
    Task<int> GetUnreadCountAsync(int userId);
    Task MarkAsReadAsync(int notificationId, int userId);
    Task MarkAllAsReadAsync(int userId);
    Task CreateAndSendAsync(int userId, string title, string message, NotificationType type, int? relatedIncidentId);
}
