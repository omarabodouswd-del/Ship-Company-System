namespace ShipCompany.Domain.Entities;

public class Incident
{
    public int IncidentId { get; set; }
    public string IncidentCode { get; set; } = string.Empty;
    public int VesselId { get; set; }
    public int? VoyageId { get; set; }
    public DateTime IncidentDate { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public bool IsResolved { get; set; } = false;
}
