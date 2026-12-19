namespace ShipCompany.Domain.Entities;

public class Shipment
{
    public int ShipmentId { get; set; }
    public int BookingId { get; set; }
    public int HandledByAgentID { get; set; }
    public string CargoType { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Volume { get; set; }
    public int ContainerCount { get; set; } = 1;
    public string Status { get; set; } = "Received";
    public string CustomsStatus { get; set; } = "Pending";
    public string? CustomsDocument { get; set; }
    public DateTime HandledOn { get; set; }
}
