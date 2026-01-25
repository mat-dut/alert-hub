using IncidentManagmentSystem.Server.Models.Enums;
using System;

namespace IncidentManagmentSystem.Server.Models
{
    public class Incident
    {
        public int Id { get; set; }
        public required string Title { get; set; }
        public required string Description { get; set; }
        public int ReportedById { get; set; }
        public User? ReportedBy { get; set; }
        public int? AssignedToId { get; set; }
        public User? AssignedTo { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public IncidentStatus Status { get; set; }
        public Priority Priority { get; set; }
        public Category Category { get; set; }
        public ImpactLevel ImpactLevel { get; set; }
        public DateTime? ResolvedAt { get; set; }
        public DateTime? ClosedAt { get; set; }
        public string? AffectedSystems { get; set; }
    }
}
