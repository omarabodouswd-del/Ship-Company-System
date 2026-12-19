namespace ShipCompany.Domain.Entities;

public class Invoice
{
    public int InvoiceId { get; set; }
    public string InvoiceCode { get; set; } = string.Empty;
    public int BookingId { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; } = 0m;
    public string Currency { get; set; } = string.Empty;
    public string Status { get; set; } = "Unpaid";
}
