namespace ShipCompany.Domain.Entities;

public class PortIncident
{
    public int IncidentId { get; set; }
    public int ReportedByAgentID { get; set; }
    public int PortId { get; set; }
    public int? ShipmentId { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime IncidentDate { get; set; }
    public string Severity { get; set; } = "Low";
}
