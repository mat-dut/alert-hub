using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.Incident;

public class IncidentDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public IncidentStatus Status { get; set; }
    public Priority Priority { get; set; }
    public Category Category { get; set; }
    public ImpactLevel ImpactLevel { get; set; }
    public string? AffectedSystems { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public int ReportedById { get; set; }
    public string? ReportedByName { get; set; }
    public int? AssignedToId { get; set; }
    public string? AssignedToName { get; set; }

    public string StatusDisplayName => Status switch
    {
        IncidentStatus.New => "Nowy",
        IncidentStatus.InProgress => "W trakcie",
        IncidentStatus.Resolved => "Rozwiązany",
        IncidentStatus.Closed => "Zamknięty",
        IncidentStatus.Rejected => "Odrzucony",
        _ => Status.ToString()
    };

    public string PriorityDisplayName => Priority switch
    {
        Priority.Low => "Niski",
        Priority.Medium => "Średni",
        Priority.High => "Wysoki",
        Priority.Critical => "Krytyczny",
        _ => Priority.ToString()
    };

    public string CategoryDisplayName => Category switch
    {
        Category.Malware => "Malware",
        Category.PhishingAttempt => "Phishing",
        Category.DataBreach => "Wyciek danych",
        Category.UnauthorizedAccess => "Nieautoryzowany dostęp",
        Category.DDoS => "DDoS",
        Category.VulnerabilitySoftware => "Podatność oprogramowania",
        Category.Other => "Inne",
        _ => Category.ToString()
    };

    public string StatusBadgeClass => Status switch
    {
        IncidentStatus.New => "badge bg-primary",
        IncidentStatus.InProgress => "badge bg-warning text-dark",
        IncidentStatus.Resolved => "badge bg-success",
        IncidentStatus.Closed => "badge bg-secondary",
        IncidentStatus.Rejected => "badge bg-danger",
        _ => "badge bg-light"
    };

    public string PriorityBadgeClass => Priority switch
    {
        Priority.Low => "badge bg-success",
        Priority.Medium => "badge bg-info",
        Priority.High => "badge bg-warning text-dark",
        Priority.Critical => "badge bg-danger",
        _ => "badge bg-light"
    };
}
