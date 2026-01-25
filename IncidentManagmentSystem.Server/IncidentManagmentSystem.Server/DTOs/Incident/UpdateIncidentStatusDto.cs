using IncidentManagmentSystem.Server.Models.Enums;

namespace IncidentManagmentSystem.Server.DTOs.Incident;

public class UpdateIncidentStatusDto
{
    public int IncidentId { get; set; }
    public IncidentStatus NewStatus { get; set; }
    public string Message { get; set; } = string.Empty;
}
