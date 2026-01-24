using IncidentManagmentSystem.Server.DTOs.CreateTicket;

namespace IncidentManagmentSystem.Server.Interfaces
{
    public interface IIncidentRepository
    {
        Task CreateIncidentAsync(CreateIncidentDto dto);
    }
}
