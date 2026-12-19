namespace ShipCompany.Domain.Entities;

public class Customer
{
    public int UserId { get; set; }
    public string CustomerType { get; set; } = "Company";
    public string CompanyName { get; set; } = string.Empty;
    public string? TaxNumber { get; set; }
    public string? Street { get; set; }
    public string? City { get; set; }
    public string? Country { get; set; }
}
