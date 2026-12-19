namespace ShipCompany.Domain.Entities;

public class VoyageAssignment
{
    public int VoyageAssignmentId { get; set; }
    public int VoyageId { get; set; }
    public int CrewMemberId { get; set; }
    public string AssignedRole { get; set; } = string.Empty;
    public DateTime AssignmentStart { get; set; }
    public DateTime AssignmentEnd { get; set; }
}
