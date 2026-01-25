using IncidentManagmentSystem.Server.Data;
using IncidentManagmentSystem.Server.DTOs.CreateTicket;
using IncidentManagmentSystem.Server.DTOs.Incident;
using IncidentManagmentSystem.Server.DTOs.User;
using IncidentManagmentSystem.Server.Interfaces;
using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace IncidentManagmentSystem.Server.Services;

public class IncidentService : IIncidentService
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;

    public IncidentService(ApplicationDbContext context, INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    public async Task<int> CreateIncidentAsync(CreateIncidentDto dto, int userId)
    {
        var incident = new Incident
        {
            Title = dto.Title,
            Description = dto.Description,
            Category = dto.Category,
            Priority = dto.Priority,
            ImpactLevel = dto.ImpactLevel,
            AffectedSystems = dto.AffectedSystems,
            Status = IncidentStatus.New,
            ReportedById = userId,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Incidents.Add(incident);
        await _context.SaveChangesAsync();

        return incident.Id;
    }

    public async Task<List<IncidentDto>> GetIncidentsByReporterIdAsync(int userId)
    {
        return await _context.Incidents
            .Include(i => i.ReportedBy)
            .Include(i => i.AssignedTo)
            .Where(i => i.ReportedById == userId)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => MapToDto(i))
            .ToListAsync();
    }

    public async Task<List<IncidentDto>> GetAllIncidentsAsync()
    {
        return await _context.Incidents
            .Include(i => i.ReportedBy)
            .Include(i => i.AssignedTo)
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => MapToDto(i))
            .ToListAsync();
    }

    public async Task<List<IncidentDto>> GetIncidentsForUserAsync(int userId, UserRole role)
    {
        if (role == UserRole.User)
        {
            return await GetIncidentsByReporterIdAsync(userId);
        }
        return await GetAllIncidentsAsync();
    }

    public async Task<IncidentDto?> GetIncidentByIdAsync(int id, int userId, UserRole role)
    {
        var query = _context.Incidents
            .Include(i => i.ReportedBy)
            .Include(i => i.AssignedTo)
            .Where(i => i.Id == id);

        // User moze widziec tylko swoje zgloszenia
        if (role == UserRole.User)
        {
            query = query.Where(i => i.ReportedById == userId);
        }

        return await query
            .Select(i => MapToDto(i))
            .FirstOrDefaultAsync();
    }

    public async Task<(bool Success, string? Error)> AssignIncidentAsync(int incidentId, int assignToUserId, int currentUserId, UserRole currentUserRole)
    {
        // User nie moze przypisywac
        if (currentUserRole == UserRole.User)
        {
            return (false, "Brak uprawnien do przypisywania zgloszen");
        }

        // Operator moze przypisac tylko do siebie
        if (currentUserRole == UserRole.Operator && assignToUserId != currentUserId)
        {
            return (false, "Operator moze przypisac zgloszenie tylko do siebie");
        }

        var incident = await _context.Incidents.FindAsync(incidentId);
        if (incident == null)
        {
            return (false, "Zgloszenie nie zostalo znalezione");
        }

        // Sprawdz czy uzytkownik do przypisania istnieje i ma odpowiednia role
        var assignToUser = await _context.Users.FindAsync(assignToUserId);
        if (assignToUser == null)
        {
            return (false, "Uzytkownik nie zostal znaleziony");
        }

        if (assignToUser.Role == UserRole.User)
        {
            return (false, "Nie mozna przypisac zgloszenia do zwyklego uzytkownika");
        }

        incident.AssignedToId = assignToUserId;
        incident.UpdatedAt = DateTime.UtcNow;

        // Jesli status jest "Nowy", zmien na "W trakcie"
        if (incident.Status == IncidentStatus.New)
        {
            incident.Status = IncidentStatus.InProgress;
        }

        await _context.SaveChangesAsync();

        // Wyslij powiadomienie do przypisanego uzytkownika
        await _notificationService.CreateNotificationAsync(
            assignToUserId,
            "Nowe przypisanie",
            $"Przypisano Ci zgloszenie #{incidentId}: {incident.Title}",
            NotificationType.TicketAssigned,
            incidentId);

        return (true, null);
    }

    public async Task<(bool Success, string? Error)> UpdateStatusAsync(int incidentId, IncidentStatus newStatus, string message, string? imagePath, int currentUserId, UserRole currentUserRole)
    {
        // Tylko Operator i Admin moga zmieniac status
        if (currentUserRole == UserRole.User)
        {
            return (false, "Brak uprawnien do zmiany statusu");
        }

        var incident = await _context.Incidents.FindAsync(incidentId);
        if (incident == null)
        {
            return (false, "Zgloszenie nie zostalo znalezione");
        }

        // Operator moze zmieniac status tylko przypisanych do siebie zgloszen
        if (currentUserRole == UserRole.Operator && incident.AssignedToId != currentUserId)
        {
            return (false, "Mozesz zmieniac status tylko zgloszen przypisanych do Ciebie");
        }

        var oldStatus = incident.Status;

        // Utworz wpis aktualizacji
        var update = new IncidentUpdate
        {
            IncidentId = incidentId,
            UserId = currentUserId,
            Message = message,
            ImagePath = imagePath,
            OldStatus = oldStatus,
            NewStatus = newStatus,
            CreatedAt = DateTime.UtcNow
        };

        // Aktualizuj status incydentu
        incident.Status = newStatus;
        incident.UpdatedAt = DateTime.UtcNow;

        // Ustaw daty rozwiazania/zamkniecia
        if (newStatus == IncidentStatus.Resolved && oldStatus != IncidentStatus.Resolved)
        {
            incident.ResolvedAt = DateTime.UtcNow;
        }
        else if (newStatus == IncidentStatus.Closed && oldStatus != IncidentStatus.Closed)
        {
            incident.ClosedAt = DateTime.UtcNow;
        }

        _context.IncidentUpdates.Add(update);
        await _context.SaveChangesAsync();

        // Wyslij powiadomienie do zglaszajacego o zmianie statusu
        await _notificationService.CreateNotificationAsync(
            incident.ReportedById,
            "Zmiana statusu",
            $"Status zgloszenia #{incidentId}: {incident.Title} zmieniono na {GetStatusName(newStatus)}",
            NotificationType.TicketStatusChanged,
            incidentId);

        return (true, null);
    }

    private static string GetStatusName(IncidentStatus status) => status switch
    {
        IncidentStatus.New => "Nowy",
        IncidentStatus.InProgress => "W trakcie",
        IncidentStatus.Resolved => "Rozwiazany",
        IncidentStatus.Closed => "Zamkniety",
        _ => status.ToString()
    };

    public async Task<List<IncidentUpdateDto>> GetIncidentUpdatesAsync(int incidentId)
    {
        return await _context.IncidentUpdates
            .Include(u => u.User)
            .Where(u => u.IncidentId == incidentId)
            .OrderByDescending(u => u.CreatedAt)
            .Select(u => new IncidentUpdateDto
            {
                Id = u.Id,
                UserId = u.UserId,
                UserName = u.User != null ? $"{u.User.FirstName} {u.User.LastName}" : "Nieznany",
                Message = u.Message,
                ImagePath = u.ImagePath,
                OldStatus = u.OldStatus,
                NewStatus = u.NewStatus,
                CreatedAt = u.CreatedAt
            })
            .ToListAsync();
    }

    public async Task<List<UserDto>> GetAvailableOperatorsAsync()
    {
        return await _context.Users
            .Where(u => u.IsActive && (u.Role == UserRole.Operator || u.Role == UserRole.Administrator))
            .OrderBy(u => u.FirstName)
            .ThenBy(u => u.LastName)
            .Select(u => new UserDto
            {
                Id = u.Id,
                Email = u.Email ?? string.Empty,
                FirstName = u.FirstName,
                LastName = u.LastName,
                Department = u.Department,
                Role = u.Role,
                IsActive = u.IsActive,
                CreatedAt = u.CreatedAt,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();
    }

    private static IncidentDto MapToDto(Incident i) => new()
    {
        Id = i.Id,
        Title = i.Title,
        Description = i.Description,
        Status = i.Status,
        Priority = i.Priority,
        Category = i.Category,
        ImpactLevel = i.ImpactLevel,
        AffectedSystems = i.AffectedSystems,
        CreatedAt = i.CreatedAt,
        UpdatedAt = i.UpdatedAt,
        ResolvedAt = i.ResolvedAt,
        ClosedAt = i.ClosedAt,
        ReportedById = i.ReportedById,
        ReportedByName = i.ReportedBy != null ? $"{i.ReportedBy.FirstName} {i.ReportedBy.LastName}" : null,
        AssignedToId = i.AssignedToId,
        AssignedToName = i.AssignedTo != null ? $"{i.AssignedTo.FirstName} {i.AssignedTo.LastName}" : null
    };
}
