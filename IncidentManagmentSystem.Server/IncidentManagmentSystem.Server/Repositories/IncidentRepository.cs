using IncidentManagmentSystem.Server.Data;
using IncidentManagmentSystem.Server.DTOs.CreateTicket;
using IncidentManagmentSystem.Server.Interfaces;
using IncidentManagmentSystem.Server.Models;
using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly ApplicationDbContext _context;

        public IncidentRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task CreateIncidentAsync(CreateIncidentDto dto)
        {
            var incident = new Incident
            {
                Title = dto.Title,
                Description = dto.Description,
                Category = dto.Category,
                Priority = dto.Priority,
                ImpactLevel = dto.ImpactLevel,
                AffectedSystems = dto.AffectedSystems,
                Status = (int)IncidentStatus.New,
                ReportedById = dto.ReportedById,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Incidents.Add(incident);
            await _context.SaveChangesAsync();
        }
    }
}
