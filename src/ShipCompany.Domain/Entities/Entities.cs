using System.ComponentModel.DataAnnotations;

namespace ShipCompany.Domain.Entities;

public sealed class User
{
    public int UserID { get; set; }
    [Required, StringLength(80)] public string Username { get; set; } = string.Empty;
    [Required, StringLength(255)] public string Password { get; set; } = string.Empty;
    [Required, StringLength(150)] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254)] public string Email { get; set; } = string.Empty;
    [StringLength(30)] public string? Phone { get; set; }
    public Admin? Admin { get; set; }
    public Customer? Customer { get; set; }
    public PortAgent? PortAgent { get; set; }
    public CrewManager? CrewManager { get; set; }
}

public sealed class Admin
{
    public int UserID { get; set; }
    public bool IsFirstAdmin { get; set; }
    public DateTime? CreatedOn { get; set; }
    public int? CreatedByAdminID { get; set; }
    public User User { get; set; } = null!;
    public Admin? CreatedByAdmin { get; set; }
    public ICollection<Admin> CreatedAdmins { get; set; } = new List<Admin>();
}

public sealed class Customer
{
    public int UserID { get; set; }
    [Required, StringLength(20)] public string CustomerType { get; set; } = "Individual";
    [StringLength(150)] public string? CompanyName { get; set; }
    [StringLength(40)] public string? TaxNumber { get; set; }
    [StringLength(120)] public string? Street { get; set; }
    [StringLength(80)] public string? City { get; set; }
    [StringLength(80)] public string? Country { get; set; }
    public User User { get; set; } = null!;
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<CargoClaim> Claims { get; set; } = new List<CargoClaim>();
}

public sealed class PortAgent
{
    public int UserID { get; set; }
    [Required, StringLength(80)] public string JobTitle { get; set; } = string.Empty;
    [Required, StringLength(30)] public string ShiftType { get; set; } = "Day";
    public DateTime StartDate { get; set; }
    public int PortID { get; set; }
    public User User { get; set; } = null!;
    public Port Port { get; set; } = null!;
}

public sealed class CrewManager
{
    public int UserID { get; set; }
    [Required, StringLength(100)] public string Department { get; set; } = string.Empty;
    [StringLength(120)] public string? OfficeLocation { get; set; }
    public User User { get; set; } = null!;
    public ICollection<CrewMember> CrewMembers { get; set; } = new List<CrewMember>();
}

public sealed class VesselType
{
    public int TypeID { get; set; }
    [Required, StringLength(80)] public string TypeName { get; set; } = string.Empty;
    [StringLength(500)] public string? Description { get; set; }
    public ICollection<Vessel> Vessels { get; set; } = new List<Vessel>();
}

public sealed class Vessel
{
    public int VesselID { get; set; }
    [Required, StringLength(12)] public string IMONumber { get; set; } = string.Empty;
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    // company("Egyptian Tanker Co")
    [Required, StringLength(150)] public string OperatorCompany { get; set; } = string.Empty;
    public decimal CapacityWeight { get; set; }
    public decimal CapacityVolume { get; set; }
    public int YearBuilt { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Active";
    public int TypeID { get; set; }
    public int RegisteredByAdminID { get; set; }
    public DateTime RegisteredOn { get; set; }
    public VesselType VesselType { get; set; } = null!;
    public Admin RegisteredByAdmin { get; set; } = null!;
    public ICollection<VesselCertificate> Certificates { get; set; } = new List<VesselCertificate>();
    public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; } = new List<MaintenanceRecord>();
    public ICollection<Voyage> Voyages { get; set; } = new List<Voyage>();
}

public sealed class VesselCertificate
{
    public int CertificateID { get; set; }
    public int VesselID { get; set; }
    [Required, StringLength(100)] public string CertificateType { get; set; } = string.Empty;
    [Required, StringLength(150)] public string Insurer { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public Vessel Vessel { get; set; } = null!;
}

public sealed class MaintenanceRecord
{
    public int MaintenanceID { get; set; }
    public int VesselID { get; set; }
    public int? ReviewedByAdminID { get; set; }
    [Required, StringLength(1000)] public string Description { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public DateTime? ScheduledDate { get; set; }
    public DateTime? CompletionDate { get; set; }
    public decimal Cost { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Requested";
    public DateTime? ReviewedOn { get; set; }
    public Vessel Vessel { get; set; } = null!;
    public Admin? ReviewedByAdmin { get; set; }
}

public sealed class Port
{
    public int PortID { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Country { get; set; } = string.Empty;
    [Required, StringLength(80)] public string City { get; set; } = string.Empty;
    public decimal Latitude { get; set; }
    public decimal Longitude { get; set; }
    public ICollection<PortFacility> Facilities { get; set; } = new List<PortFacility>();
    public ICollection<PortAgent> PortAgents { get; set; } = new List<PortAgent>();
}

public sealed class PortFacility
{
    public int PortID { get; set; }
    [Required, StringLength(100)] public string Facility { get; set; } = string.Empty;
    public Port Port { get; set; } = null!;
}

public sealed class Route
{
    public int RouteID { get; set; }
    [Required, StringLength(120)] public string RouteName { get; set; } = string.Empty;
    public decimal DistanceNM { get; set; }
    public int OriginPortID { get; set; }
    public int DestinationPortID { get; set; }
    public int DefinedByAdminID { get; set; }
    public Port OriginPort { get; set; } = null!;
    public Port DestinationPort { get; set; } = null!;
    public Admin DefinedByAdmin { get; set; } = null!;
    public ICollection<RouteStop> Stops { get; set; } = new List<RouteStop>();
    public ICollection<Voyage> Voyages { get; set; } = new List<Voyage>();
}

public sealed class RouteStop
{
    public int RouteID { get; set; }
    public int PortID { get; set; }
    public int StopOrder { get; set; }
    public Route Route { get; set; } = null!;
    public Port Port { get; set; } = null!;
}

public sealed class Voyage
{
    public int VoyageID { get; set; }
    public int RouteID { get; set; }
    public int VesselID { get; set; }
    public int ScheduledByAdminID { get; set; }
    public int? VerifiedByAgentID { get; set; }
    public DateTime DepartureDate { get; set; }
    public DateTime ArrivalDate { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Scheduled";
    public bool DepartureApproved { get; set; }
    public DateTime ScheduledOn { get; set; }
    public DateTime? VerifiedOn { get; set; }
    public Route Route { get; set; } = null!;
    public Vessel Vessel { get; set; } = null!;
    public Admin ScheduledByAdmin { get; set; } = null!;
    public PortAgent? VerifiedByAgent { get; set; }
    public ICollection<Booking> Bookings { get; set; } = new List<Booking>();
    public ICollection<CrewAssignment> CrewAssignments { get; set; } = new List<CrewAssignment>();
}

public sealed class Booking
{
    public int BookingID { get; set; }
    public int CustomerID { get; set; }
    public int VoyageID { get; set; }
    public DateTime BookingDate { get; set; }
    public DateTime CutoffDate { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Pending";
    public decimal CancellationFee { get; set; }
    public DateTime BookedOn { get; set; }
    public Customer Customer { get; set; } = null!;
    public Voyage Voyage { get; set; } = null!;
    public Invoice? Invoice { get; set; }
    public ICollection<Shipment> Shipments { get; set; } = new List<Shipment>();
}

public sealed class Shipment
{
    public int ShipmentID { get; set; }
    public int BookingID { get; set; }
    public int? HandledByAgentID { get; set; }
    [Required, StringLength(100)] public string CargoType { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Volume { get; set; }
    public int ContainerCount { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Booked";
    [Required, StringLength(30)] public string CustomsStatus { get; set; } = "Pending";
    [StringLength(500)] public string? CustomsDocument { get; set; }
    public DateTime? HandledOn { get; set; }
    public Booking Booking { get; set; } = null!;
    public PortAgent? HandledByAgent { get; set; }
    public ICollection<Container> Containers { get; set; } = new List<Container>();
}

public sealed class Container
{
    public int ContainerID { get; set; }
    public int? ShipmentID { get; set; }
    [Required, StringLength(20)] public string ContainerNumber { get; set; } = string.Empty;
    [Required, StringLength(20)] public string Size { get; set; } = string.Empty;
    [Required, StringLength(40)] public string ContainerType { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Status { get; set; } = "Available";
    [StringLength(120)] public string? YardLocation { get; set; }
    public DateTime? AssignedOn { get; set; }
    public Shipment? Shipment { get; set; }
}

public sealed class Invoice
{
    public int InvoiceID { get; set; }
    public int BookingID { get; set; }
    public decimal Amount { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime DueDate { get; set; }
    [Required, StringLength(30)] public string PaymentStatus { get; set; } = "Unpaid";
    [StringLength(30)] public string? PaymentMethod { get; set; }
    public DateTime? PaymentDate { get; set; }
    public Booking Booking { get; set; } = null!;
}

public sealed class CargoClaim
{
    public int ClaimID { get; set; }
    public int CustomerID { get; set; }
    public int ShipmentID { get; set; }
    public int? ResolvedByAdminID { get; set; }
    [Required, StringLength(50)] public string ClaimType { get; set; } = string.Empty;
    [Required, StringLength(1500)] public string Description { get; set; } = string.Empty;
    public DateTime ClaimDate { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Submitted";
    [StringLength(1500)] public string? Resolution { get; set; }
    public DateTime? ResolvedOn { get; set; }
    public Customer Customer { get; set; } = null!;
    public Shipment Shipment { get; set; } = null!;
    public Admin? ResolvedByAdmin { get; set; }
}

public sealed class PortIncident
{
    public int IncidentID { get; set; }
    public int ReportedByAgentID { get; set; }
    public int PortID { get; set; }
    public int? ShipmentID { get; set; }
    [Required, StringLength(80)] public string IncidentType { get; set; } = string.Empty;
    [Required, StringLength(1500)] public string Description { get; set; } = string.Empty;
    public DateTime IncidentDate { get; set; }
    [Required, StringLength(20)] public string Severity { get; set; } = "Low";
    public PortAgent ReportedByAgent { get; set; } = null!;
    public Port Port { get; set; } = null!;
    public Shipment? Shipment { get; set; }
}

public sealed class CrewMember
{
    public int CrewID { get; set; }
    public int RegisteredByManagerID { get; set; }
    [Required, StringLength(120)] public string FullName { get; set; } = string.Empty;
    [Required, StringLength(80)] public string Rank { get; set; } = string.Empty;
    [Required, StringLength(30)] public string Phone { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    [Required, StringLength(30)] public string Status { get; set; } = "Active";
    public DateTime RegisteredOn { get; set; }
    public CrewManager RegisteredByManager { get; set; } = null!;
    public ICollection<Certification> Certifications { get; set; } = new List<Certification>();
    public ICollection<CrewAssignment> VoyageAssignments { get; set; } = new List<CrewAssignment>();
}

public sealed class Certification
{
    public int CertificationID { get; set; }
    public int CrewID { get; set; }
    [Required, StringLength(120)] public string CertificationName { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
    public CrewMember CrewMember { get; set; } = null!;
}

public sealed class CrewAssignment
{
    public int CrewID { get; set; }
    public int VoyageID { get; set; }
    [Required, StringLength(80)] public string Role { get; set; } = string.Empty;
    public DateTime AssignedOn { get; set; }
    public decimal HoursWorked { get; set; }
    public CrewMember CrewMember { get; set; } = null!;
    public Voyage Voyage { get; set; } = null!;
}
