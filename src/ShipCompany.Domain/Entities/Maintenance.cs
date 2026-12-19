namespace ShipCompany.Domain.Entities;

public class Maintenance
{
    public int MaintenanceId { get; set; }
    public int VesselId { get; set; }
    public string MaintenanceType { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal Cost { get; set; }
    public string Status { get; set; } = "Scheduled";
}
