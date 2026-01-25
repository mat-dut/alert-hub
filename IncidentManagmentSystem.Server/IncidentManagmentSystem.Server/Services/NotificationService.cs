using IncidentManagmentSystem.Server.Data;
using IncidentManagmentSystem.Server.DTOs.Notification;
using IncidentManagmentSystem.Server.Interfaces;
using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace IncidentManagmentSystem.Server.Services;

public class NotificationService : INotificationService
{
    private readonly IDbContextFactory<ApplicationDbContext> _contextFactory;

    public NotificationService(IDbContextFactory<ApplicationDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<List<NotificationDto>> GetUserNotificationsAsync(int userId, int limit = 20)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Notifications
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .Take(limit)
            .Select(n => new NotificationDto
            {
                Id = n.Id,
                Title = n.Title,
                Message = n.Message,
                Type = n.Type,
                IsRead = n.IsRead,
                CreatedAt = n.CreatedAt,
                RelatedIncidentId = n.RelatedIncidentId
            })
            .ToListAsync();
    }

    public async Task<int> GetUnreadCountAsync(int userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        return await context.Notifications
            .CountAsync(n => n.UserId == userId && !n.IsRead);
    }

    public async Task MarkAsReadAsync(int notificationId, int userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var notification = await context.Notifications
            .FirstOrDefaultAsync(n => n.Id == notificationId && n.UserId == userId);

        if (notification != null && !notification.IsRead)
        {
            notification.IsRead = true;
            await context.SaveChangesAsync();
        }
    }

    public async Task MarkAllAsReadAsync(int userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await context.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .ExecuteUpdateAsync(s => s.SetProperty(n => n.IsRead, true));
    }

    public async Task CreateNotificationAsync(int userId, string title, string message, NotificationType type, int? relatedIncidentId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        var notification = new Notification
        {
            UserId = userId,
            Title = title,
            Message = message,
            Type = type,
            IsRead = false,
            CreatedAt = DateTime.UtcNow,
            RelatedIncidentId = relatedIncidentId
        };

        context.Notifications.Add(notification);
        await context.SaveChangesAsync();
    }

    public async Task DeleteNotificationAsync(int notificationId, int userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await context.Notifications
            .Where(n => n.Id == notificationId && n.UserId == userId)
            .ExecuteDeleteAsync();
    }

    public async Task DeleteAllNotificationsAsync(int userId)
    {
        await using var context = await _contextFactory.CreateDbContextAsync();
        await context.Notifications
            .Where(n => n.UserId == userId)
            .ExecuteDeleteAsync();
    }
}
