namespace ShipCompany.Domain.Entities;

public class Voyage
{
    public int VoyageId { get; set; }
    public string VoyageCode { get; set; } = string.Empty;
    public int RouteId { get; set; }
    public int VesselId { get; set; }
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    public string Status { get; set; } = "Scheduled";
}
