namespace ShipCompany.Domain.Entities;

public class CrewAssignment
{
    public int CrewMemberId { get; set; }
    public int VoyageId { get; set; }
    public string Role { get; set; } = string.Empty;
    public DateTime AssignedOn { get; set; }
    public decimal HoursWorked { get; set; }
}
