namespace IncidentManagmentSystem.Server.DTOs.Statistics
{
    public class DashboardStatisticsDto
    {
        public int TotalIncidents { get; set; }
        public int NewIncidents { get; set; }
        public int InProgressIncidents { get; set; }
        public int ResolvedIncidents { get; set; }
        public int ClosedIncidents { get; set; }
        public List<DepartmentStatisticDto> DepartmentStats { get; set; } = new();
        public List<StatusStatisticDto> StatusStats { get; set; } = new();
        public List<PriorityStatisticDto> PriorityStats { get; set; } = new();
    }
}
