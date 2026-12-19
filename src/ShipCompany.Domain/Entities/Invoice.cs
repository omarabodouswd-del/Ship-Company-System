namespace ShipCompany.Domain.Entities;

public class Invoice
{
    public int InvoiceId { get; set; }
    public int BookingId { get; set; }
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public string PaymentStatus { get; set; } = "Unpaid";
    public string? PaymentMethod { get; set; }
    public DateTime? PaymentDate { get; set; }
}
