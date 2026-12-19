namespace ShipCompany.Domain.Entities;

public class Booking
{
    public int BookingId { get; set; }
    public string BookingCode { get; set; } = string.Empty;
    public int CustomerId { get; set; }
    public int VoyageId { get; set; }
    public DateTime BookingDate { get; set; }
    public decimal TotalWeightTons { get; set; }
    public decimal TotalVolumeM3 { get; set; }
    public string Status { get; set; } = "Pending";
    public string? Notes { get; set; }
}
