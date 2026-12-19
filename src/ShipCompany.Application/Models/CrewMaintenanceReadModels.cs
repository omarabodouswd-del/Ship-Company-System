namespace ShipCompany.Application.Models;

public sealed class CrewListRow
{
    public int CrewMemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string RegisteredByManagerName { get; set; } = string.Empty;
    public int ActiveAssignments { get; set; }
}

public sealed class CrewDetailRow
{
    public int CrewMemberId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public string? PhoneNumber { get; set; }
    public string Status { get; set; } = string.Empty;
    public int RegisteredByManagerID { get; set; }
    public List<CertificationRow> Certifications { get; set; } = new();
    public List<CrewAssignmentRow> Assignments { get; set; } = new();
}

public sealed class CertificationRow
{
    public int CertificationId { get; set; }
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;
    public string CertificationName { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int DaysToExpiry => (ExpiryDate.Date - DateTime.UtcNow.Date).Days;
}

public sealed class CrewAssignmentRow
{
    public int CrewMemberId { get; set; }
    public string CrewName { get; set; } = string.Empty;
    public int VoyageId { get; set; }
    public string VoyageLabel { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime AssignedOn { get; set; }
    public decimal HoursWorked { get; set; }
}

public sealed class MaintenanceListRow
{
    public int MaintenanceId { get; set; }
    public int VesselId { get; set; }
    public string VesselName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public decimal Cost { get; set; }
    public string Status { get; set; } = string.Empty;
    public string ReviewedByName { get; set; } = string.Empty;
    public DateTime? ReviewedOn { get; set; }
}

public sealed class IncidentListRow
{
    public int IncidentId { get; set; }
    public string PortName { get; set; } = string.Empty;
    public int PortId { get; set; }
    public int? ShipmentId { get; set; }
    public string? ShipmentLabel { get; set; }
    public DateTime IncidentDate { get; set; }
    public string IncidentType { get; set; } = string.Empty;
    public string Severity { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string ReportedByAgentName { get; set; } = string.Empty;
}

public sealed class VesselCertificateRow
{
    public int CertificateId { get; set; }
    public int VesselId { get; set; }
    public string VesselName { get; set; } = string.Empty;
    public string CertificateType { get; set; } = string.Empty;
    public string? Insurer { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public int DaysToExpiry => (ExpiryDate.Date - DateTime.UtcNow.Date).Days;
}
