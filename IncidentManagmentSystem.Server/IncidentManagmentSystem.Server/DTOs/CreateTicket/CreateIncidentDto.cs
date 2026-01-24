using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.CreateTicket
{
    public class CreateIncidentDto
    {
        public  string Title { get; set; }
        public  string Description { get; set; }
        public Category Category { get; set; }
        public Priority Priority { get; set; }
        public ImpactLevel ImpactLevel { get; set; }
        public int ReportedById { get; set; }
        public string? AffectedSystems { get; set; }
    }
}
