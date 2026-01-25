using IncidentManagmentSystem.Server.DTOs.CreateTicket;
using IncidentManagmentSystem.Server.DTOs.Incident;
using IncidentManagmentSystem.Server.DTOs.User;
using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.Interfaces;

public interface IIncidentService
{
    Task<int> CreateIncidentAsync(CreateIncidentDto dto, int userId);
    Task<List<IncidentDto>> GetIncidentsByReporterIdAsync(int userId);
    Task<List<IncidentDto>> GetAllIncidentsAsync();
    Task<List<IncidentDto>> GetIncidentsForUserAsync(int userId, UserRole role);
    Task<IncidentDto?> GetIncidentByIdAsync(int id, int userId, UserRole role);
    Task<(bool Success, string? Error)> AssignIncidentAsync(int incidentId, int assignToUserId, int currentUserId, UserRole currentUserRole);
    Task<(bool Success, string? Error)> UpdateStatusAsync(int incidentId, IncidentStatus newStatus, string message, string? imagePath, int currentUserId, UserRole currentUserRole);
    Task<List<IncidentUpdateDto>> GetIncidentUpdatesAsync(int incidentId);
    Task<List<UserDto>> GetAvailableOperatorsAsync();
}
