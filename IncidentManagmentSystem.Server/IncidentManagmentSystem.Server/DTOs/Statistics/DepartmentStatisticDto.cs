namespace IncidentManagmentSystem.Server.DTOs.Statistics
{
    public class DepartmentStatisticDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int TotalIncidents { get; set; }
        public int NewIncidents { get; set; }
        public int InProgressIncidents { get; set; }
        public int ResolvedIncidents { get; set; }
        public int ClosedIncidents { get; set; }
    }
}
