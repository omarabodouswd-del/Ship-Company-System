namespace ShipCompany.Domain.Entities;

public class CrewMember
{
    public int CrewMemberId { get; set; }
    public int RegisteredByManagerID { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public string Status { get; set; } = "Active";
    public DateTime RegisteredOn { get; set; }
}
