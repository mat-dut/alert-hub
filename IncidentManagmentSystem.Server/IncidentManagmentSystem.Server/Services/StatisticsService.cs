using IncidentManagmentSystem.Server.Data;
using IncidentManagmentSystem.Server.DTOs.Statistics;
using IncidentManagmentSystem.Server.Interfaces;
using IncidentManagmentSystem.Server.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace IncidentManagmentSystem.Server.Services;
public class StatisticsService : IStatisticsService
{
    private readonly ApplicationDbContext _context;

    public StatisticsService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
    {
        var incidents = await _context.Incidents
            .Include(i => i.ReportedBy)
            .ToListAsync();

        var totalIncidents = incidents.Count;
        var newIncidents = incidents.Count(i => i.Status == IncidentStatus.New);
        var inProgressIncidents = incidents.Count(i => i.Status == IncidentStatus.InProgress);
        var resolvedIncidents = incidents.Count(i => i.Status == IncidentStatus.Resolved);
        var closedIncidents = incidents.Count(i => i.Status == IncidentStatus.Closed);

        // Podział po departamentach
        var departmentStats = incidents
            .GroupBy(i => i.ReportedBy?.Department ?? "Brak departamentu")
            .Select(g => new DepartmentStatisticDto
            {
                DepartmentName = g.Key,
                TotalIncidents = g.Count(),
                NewIncidents = g.Count(i => i.Status == IncidentStatus.New),
                InProgressIncidents = g.Count(i => i.Status == IncidentStatus.InProgress),
                ResolvedIncidents = g.Count(i => i.Status == IncidentStatus.Resolved),
                ClosedIncidents = g.Count(i => i.Status == IncidentStatus.Closed)
            })
            .OrderByDescending(d => d.TotalIncidents)
            .ToList();

        // Podział po statusach
        var statusStats = new List<StatusStatisticDto>
        {
            new() { Status = "Nowe", Count = newIncidents, Percentage = totalIncidents > 0 ? (newIncidents * 100.0) / totalIncidents : 0 },
            new() { Status = "W trakcie", Count = inProgressIncidents, Percentage = totalIncidents > 0 ? (inProgressIncidents * 100.0) / totalIncidents : 0 },
            new() { Status = "Rozwiązane", Count = resolvedIncidents, Percentage = totalIncidents > 0 ? (resolvedIncidents * 100.0) / totalIncidents : 0 },
            new() { Status = "Zamknięte", Count = closedIncidents, Percentage = totalIncidents > 0 ? (closedIncidents * 100.0) / totalIncidents : 0 }
        };

        // Podział po priorytetach
        var priorityStats = incidents
            .GroupBy(i => i.Priority.ToString())
            .Select(g => new PriorityStatisticDto
            {
                Priority = g.Key,
                Count = g.Count()
            })
            .ToList();

        return new DashboardStatisticsDto
        {
            TotalIncidents = totalIncidents,
            NewIncidents = newIncidents,
            InProgressIncidents = inProgressIncidents,
            ResolvedIncidents = resolvedIncidents,
            ClosedIncidents = closedIncidents,
            DepartmentStats = departmentStats,
            StatusStats = statusStats,
            PriorityStats = priorityStats
        };
    }
}







