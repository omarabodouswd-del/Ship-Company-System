namespace ShipCompany.Domain.Entities;

public class MaintenanceRecord
{
    public int MaintenanceId { get; set; }
    public int VesselId { get; set; }
    public int ReviewedByAdminID { get; set; }
    public string? Description { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public decimal Cost { get; set; }
    public string Status { get; set; } = "Requested";
    public DateTime? ReviewedOn { get; set; }
}
