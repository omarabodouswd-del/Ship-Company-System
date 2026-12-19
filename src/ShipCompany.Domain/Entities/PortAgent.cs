namespace ShipCompany.Domain.Entities;

public class PortAgent
{
    public int UserId { get; set; }
    public string? JobTitle { get; set; }
    public string ShiftType { get; set; } = "Day";
    public DateTime? StartDate { get; set; }
    public int PortId { get; set; }
}
