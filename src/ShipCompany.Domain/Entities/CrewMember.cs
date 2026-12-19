namespace ShipCompany.Domain.Entities;

public class CrewMember
{
    public int CrewMemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Nationality { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime HireDate { get; set; }
    public string? PhoneNumber { get; set; }
    public string Status { get; set; } = "Active";
}
