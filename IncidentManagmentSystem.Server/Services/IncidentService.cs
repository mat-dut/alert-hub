using IncidentManagmentSystem.Server.Data;
using IncidentManagmentSystem.Server.DTOs.CreateTicket;
using IncidentManagmentSystem.Server.Interfaces;
using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.Services;

public class IncidentService : IIncidentService
{
    private readonly ApplicationDbContext _context;

    public IncidentService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task CreateIncidentAsync(CreateIncidentDto dto, int userId)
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
    }
}
