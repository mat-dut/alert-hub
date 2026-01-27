using IncidentManagmentSystem.Server.DTOs.Statistics;
using IncidentManagmentSystem.Server.Services;

namespace IncidentManagmentSystem.Server.Interfaces
{
    public interface IStatisticsService
    {
        Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
    }
}
