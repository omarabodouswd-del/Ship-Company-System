namespace ShipCompany.Domain.Entities;

public class Customer
{
    public int UserId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? Address { get; set; }
}
