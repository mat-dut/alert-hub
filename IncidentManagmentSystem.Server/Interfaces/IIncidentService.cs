using IncidentManagmentSystem.Server.DTOs.CreateTicket;

namespace IncidentManagmentSystem.Server.Interfaces;

public interface IIncidentService
{
    Task CreateIncidentAsync(CreateIncidentDto dto, int userId);
}
