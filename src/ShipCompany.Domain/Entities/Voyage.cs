namespace ShipCompany.Domain.Entities;

public class Voyage
{
    public int VoyageId { get; set; }
    public int RouteId { get; set; }
    public int VesselId { get; set; }
    public int ScheduledByAdminID { get; set; }
    public int? VerifiedByAgentID { get; set; }
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    public string Status { get; set; } = "Scheduled";
    public bool DepartureApproved { get; set; }
    public DateTime ScheduledOn { get; set; }
    public DateTime? VerifiedOn { get; set; }
}
