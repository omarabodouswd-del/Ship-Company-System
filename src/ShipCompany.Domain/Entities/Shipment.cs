namespace ShipCompany.Domain.Entities;

public class Shipment
{
    public int ShipmentId { get; set; }
    public string ShipmentCode { get; set; } = string.Empty;
    public int BookingId { get; set; }
    public int VoyageId { get; set; }
    public string? Description { get; set; }
    public decimal WeightTons { get; set; }
    public decimal VolumeM3 { get; set; }
    public string Status { get; set; } = "Pending";
}
