namespace ShipCompany.Domain.Entities;

public class Booking
{
    public int BookingId { get; set; }
    public int CustomerId { get; set; }
    public int VoyageId { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CutoffDate { get; set; }
    public string Status { get; set; } = "Pending";
    public decimal CancellationFee { get; set; }
    public DateTime BookedOn { get; set; }
}
