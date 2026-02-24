namespace IncidentManagmentSystem.Server.DTOs.Statistics
{
    public class StatusStatisticDto
    {
        public string Status { get; set; } = string.Empty;
        public int Count { get; set; }
        public double Percentage { get; set; }
    }
}
