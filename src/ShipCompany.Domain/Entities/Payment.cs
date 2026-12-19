namespace ShipCompany.Domain.Entities;

public class Payment
{
    public int PaymentId { get; set; }
    public string PaymentCode { get; set; } = string.Empty;
    public int InvoiceId { get; set; }
    public DateTime PaymentDate { get; set; }
    public decimal Amount { get; set; }
    public string Method { get; set; } = string.Empty;
    public string? Reference { get; set; }
}
