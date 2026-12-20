using System.ComponentModel.DataAnnotations;

namespace ShipCompany.Application.Models;

public sealed class LoginForm
{
    [Required, StringLength(80), Display(Name = "Username")] public string Username { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(200), Display(Name = "Password")] public string Password { get; set; } = string.Empty;
}

public sealed class CustomerSignUpForm
{
    [Required, StringLength(80), Display(Name = "Username")] public string Username { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 12), Display(Name = "Password")] public string Password { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(100), Compare(nameof(Password)), Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = string.Empty;
    [Required, StringLength(150), Display(Name = "Full name")] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254), Display(Name = "Email")] public string Email { get; set; } = string.Empty;
    [StringLength(30), Display(Name = "Phone")] public string? Phone { get; set; }
    [Required, Display(Name = "Account type")] public string CustomerType { get; set; } = "Individual";
    [StringLength(150), Display(Name = "Company name")] public string? CompanyName { get; set; }
    [StringLength(40), Display(Name = "Tax number")] public string? TaxNumber { get; set; }
    [StringLength(120), Display(Name = "Street")] public string? Street { get; set; }
    [StringLength(80), Display(Name = "City")] public string? City { get; set; }
    [StringLength(80), Display(Name = "Country")] public string? Country { get; set; }
}

public sealed class CustomerProfileForm
{
    [Required, StringLength(150), Display(Name = "Full name")] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254), Display(Name = "Email")] public string Email { get; set; } = string.Empty;
    [StringLength(30), Display(Name = "Phone")] public string? Phone { get; set; }
    [Required, Display(Name = "Account type")] public string CustomerType { get; set; } = "Individual";
    [StringLength(150), Display(Name = "Company name")] public string? CompanyName { get; set; }
    [StringLength(40), Display(Name = "Tax number")] public string? TaxNumber { get; set; }
    [StringLength(120), Display(Name = "Street")] public string? Street { get; set; }
    [StringLength(80), Display(Name = "City")] public string? City { get; set; }
    [StringLength(80), Display(Name = "Country")] public string? Country { get; set; }
}

public sealed class PasswordChangeForm
{
    [Required, DataType(DataType.Password), Display(Name = "Current password")] public string CurrentPassword { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 12), Display(Name = "New password")] public string NewPassword { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), Compare(nameof(NewPassword)), Display(Name = "Confirm new password")] public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class VesselTypeForm
{
    public int? TypeID { get; set; }
    [Required, StringLength(80), Display(Name = "Type name")] public string TypeName { get; set; } = string.Empty;
    [StringLength(500), Display(Name = "Description")] public string? Description { get; set; }
}

public sealed class VesselForm
{
    public int? VesselID { get; set; }
    [Required, StringLength(12), Display(Name = "IMO or synthetic ID")] public string IMONumber { get; set; } = string.Empty;
    [Required, StringLength(120), Display(Name = "Name")] public string Name { get; set; } = string.Empty;
    [Required, StringLength(150), Display(Name = "Operating company")] public string OperatorCompany { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Weight capacity")] public decimal CapacityWeight { get; set; }
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Volume capacity")] public decimal CapacityVolume { get; set; }
    [Range(1800, 2100), Display(Name = "Year built")] public int YearBuilt { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Active";
    [Range(1, int.MaxValue), Display(Name = "Vessel type")] public int TypeID { get; set; }
}

public sealed class PortForm
{
    public int? PortID { get; set; }
    [Required, StringLength(120), Display(Name = "Name")] public string Name { get; set; } = string.Empty;
    [Required, StringLength(80), Display(Name = "Country")] public string Country { get; set; } = string.Empty;
    [Required, StringLength(80), Display(Name = "City")] public string City { get; set; } = string.Empty;
    [Range(typeof(decimal), "-90", "90", ParseLimitsInInvariantCulture = true), Display(Name = "Latitude")] public decimal Latitude { get; set; }
    [Range(typeof(decimal), "-180", "180", ParseLimitsInInvariantCulture = true), Display(Name = "Longitude")] public decimal Longitude { get; set; }
    public List<string> Facilities { get; set; } = new();
}

public sealed class RouteForm
{
    public int? RouteID { get; set; }
    [Required, StringLength(120), Display(Name = "Route name")] public string RouteName { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "99999999", ParseLimitsInInvariantCulture = true), Display(Name = "Distance (nautical miles)")] public decimal DistanceNM { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Origin port")] public int OriginPortID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Destination port")] public int DestinationPortID { get; set; }
}

public sealed class RouteStopForm
{
    [Range(1, int.MaxValue), Display(Name = "Route")] public int RouteID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Port")] public int PortID { get; set; }
    [Range(1, 50), Display(Name = "Stop order")] public int StopOrder { get; set; }
}

public sealed class VoyageForm
{
    public int? VoyageID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Route")] public int RouteID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Vessel")] public int VesselID { get; set; }
    [DataType(DataType.DateTime), Display(Name = "Departure")] public DateTime DepartureDate { get; set; }
    [DataType(DataType.DateTime), Display(Name = "Arrival")] public DateTime ArrivalDate { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Scheduled";
}

public sealed class CertificateForm
{
    public int? CertificateID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Vessel")] public int VesselID { get; set; }
    [Required, StringLength(100), Display(Name = "Certificate type")] public string CertificateType { get; set; } = string.Empty;
    [Required, StringLength(150), Display(Name = "Insurer")] public string Insurer { get; set; } = string.Empty;
    [DataType(DataType.Date), Display(Name = "Issue date")] public DateTime IssueDate { get; set; }
    [DataType(DataType.Date), Display(Name = "Expiry date")] public DateTime ExpiryDate { get; set; }
}

public sealed class MaintenanceForm
{
    public int? MaintenanceID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Vessel")] public int VesselID { get; set; }
    [Required, StringLength(1000), Display(Name = "Description")] public string Description { get; set; } = string.Empty;
    [DataType(DataType.Date), Display(Name = "Request date")] public DateTime RequestDate { get; set; }
    [DataType(DataType.Date), Display(Name = "Scheduled date")] public DateTime? ScheduledDate { get; set; }
    [DataType(DataType.Date), Display(Name = "Completion date")] public DateTime? CompletionDate { get; set; }
    [Range(typeof(decimal), "0", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Cost")] public decimal Cost { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Requested";
}

public sealed class MaintenanceReviewForm
{
    [Range(1, int.MaxValue), Display(Name = "Maintenance record")] public int MaintenanceID { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Approved";
    [DataType(DataType.Date), Display(Name = "Scheduled date")] public DateTime? ScheduledDate { get; set; }
    [DataType(DataType.Date), Display(Name = "Completion date")] public DateTime? CompletionDate { get; set; }
    [Range(typeof(decimal), "0", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Cost")] public decimal Cost { get; set; }
}

public sealed class ClaimResolutionForm
{
    [Range(1, int.MaxValue), Display(Name = "Claim")] public int ClaimID { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Resolved";
    [StringLength(1500), Display(Name = "Resolution note")] public string? Resolution { get; set; }
}

public sealed class AdminBookingStatusForm
{
    [Range(1, int.MaxValue), Display(Name = "Booking")] public int BookingID { get; set; }
    [Required, Display(Name = "Booking status")] public string Status { get; set; } = "Pending";
}

public sealed class AdminShipmentStatusForm
{
    [Range(1, int.MaxValue), Display(Name = "Booking")] public int BookingID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Shipment")] public int ShipmentID { get; set; }
    [Required, Display(Name = "Shipment status")] public string Status { get; set; } = "Booked";
    [Required, Display(Name = "Customs status")] public string CustomsStatus { get; set; } = "Pending";
}

public sealed class AccountForm : IValidatableObject
{
    public int? UserID { get; set; }
    [Required, Display(Name = "Role")] public string Role { get; set; } = "PortAgent";
    [Required, StringLength(80), Display(Name = "Username")] public string Username { get; set; } = string.Empty;
    [DataType(DataType.Password), StringLength(100, MinimumLength = 12), Display(Name = "Password")] public string? Password { get; set; }
    [Required, StringLength(150), Display(Name = "Full name")] public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress, StringLength(254), Display(Name = "Email")] public string Email { get; set; } = string.Empty;
    [StringLength(30), Display(Name = "Phone")] public string? Phone { get; set; }
    [StringLength(20), Display(Name = "Account type")] public string? CustomerType { get; set; }
    [StringLength(150), Display(Name = "Company name")] public string? CompanyName { get; set; }
    [StringLength(40), Display(Name = "Tax number")] public string? TaxNumber { get; set; }
    [StringLength(120), Display(Name = "Street")] public string? Street { get; set; }
    [StringLength(80), Display(Name = "City")] public string? City { get; set; }
    [StringLength(80), Display(Name = "Country")] public string? Country { get; set; }
    [StringLength(80), Display(Name = "Job title")] public string? JobTitle { get; set; }
    [StringLength(30), Display(Name = "Shift")] public string? ShiftType { get; set; }
    [DataType(DataType.Date), Display(Name = "Start date")] public DateTime? StartDate { get; set; }
    public int? PortID { get; set; }
    [StringLength(100), Display(Name = "Department")] public string? Department { get; set; }
    [StringLength(120), Display(Name = "Office location")] public string? OfficeLocation { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Role != "Customer" && !string.IsNullOrWhiteSpace(Phone) && !new PhoneAttribute().IsValid(Phone))
        {
            yield return new ValidationResult("The Phone field is not a valid phone number.", new[] { nameof(Phone) });
        }
    }
}

public sealed class AdminPasswordResetForm
{
    [Range(1, int.MaxValue), Display(Name = "Account")] public int UserID { get; set; }
    [Required, DataType(DataType.Password), StringLength(100, MinimumLength = 12), Display(Name = "New password")] public string NewPassword { get; set; } = string.Empty;
    [Required, DataType(DataType.Password), StringLength(100), Compare(nameof(NewPassword)), Display(Name = "Confirm password")] public string ConfirmPassword { get; set; } = string.Empty;
}

public sealed class BookingForm
{
    public int? BookingID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Voyage")] public int VoyageID { get; set; }
    [DataType(DataType.Date), Display(Name = "Requested booking date")] public DateTime BookingDate { get; set; }
    [Required, StringLength(100), Display(Name = "Cargo type")] public string CargoType { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Cargo weight (tonnes)")] public decimal Weight { get; set; }
    [Range(typeof(decimal), "0.01", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Cargo volume (m³)")] public decimal Volume { get; set; }
    [Range(0, 500), Display(Name = "Container count")] public int ContainerCount { get; set; } = 1;
    [Range(typeof(decimal), "0", "999999999", ParseLimitsInInvariantCulture = true), Display(Name = "Agreed invoice amount")] public decimal InvoiceAmount { get; set; }
}

public sealed class PaymentForm
{
    [Range(1, int.MaxValue), Display(Name = "Invoice")] public int InvoiceID { get; set; }
    [Required, Display(Name = "Payment method")] public string PaymentMethod { get; set; } = "BankTransfer";
}

public sealed class ClaimForm
{
    public int? ClaimID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Shipment")] public int ShipmentID { get; set; }
    [Required, StringLength(50), Display(Name = "Claim category")] public string ClaimType { get; set; } = "Damage";
    [Required, StringLength(1500), Display(Name = "Description")] public string Description { get; set; } = string.Empty;
}

public sealed class ShipmentOperationForm
{
    [Range(1, int.MaxValue), Display(Name = "Shipment")] public int ShipmentID { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Loaded";
    [Required, Display(Name = "Customs status")] public string CustomsStatus { get; set; } = "Pending";
    [StringLength(500), Display(Name = "Customs document reference")] public string? CustomsDocument { get; set; }
}

public sealed class ContainerForm
{
    public int? ContainerID { get; set; }
    public int? ShipmentID { get; set; }
    [Required, StringLength(20), Display(Name = "Container number")] public string ContainerNumber { get; set; } = string.Empty;
    [Required, StringLength(20), Display(Name = "Size")] public string Size { get; set; } = "40ft";
    [Required, StringLength(40), Display(Name = "Container type")] public string ContainerType { get; set; } = "Dry";
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Available";
    [StringLength(120), Display(Name = "Yard location")] public string? YardLocation { get; set; }
}

public sealed class IncidentForm
{
    public int? IncidentID { get; set; }
    public int? ShipmentID { get; set; }
    [Required, StringLength(80), Display(Name = "Incident type")] public string IncidentType { get; set; } = string.Empty;
    [Required, StringLength(1500), Display(Name = "Description")] public string Description { get; set; } = string.Empty;
    [DataType(DataType.DateTime), Display(Name = "Incident date")] public DateTime IncidentDate { get; set; }
    [Required, Display(Name = "Severity")] public string Severity { get; set; } = "Low";
}

public sealed class CrewMemberForm
{
    public int? CrewID { get; set; }
    [Required, StringLength(120), Display(Name = "Full name")] public string FullName { get; set; } = string.Empty;
    [Required, StringLength(80), Display(Name = "Rank")] public string Rank { get; set; } = string.Empty;
    [Required, Phone, StringLength(30), Display(Name = "Phone")] public string Phone { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "99999999", ParseLimitsInInvariantCulture = true), Display(Name = "Monthly salary")] public decimal Salary { get; set; }
    [DataType(DataType.Date), Display(Name = "Hire date")] public DateTime HireDate { get; set; }
    [Required, Display(Name = "Status")] public string Status { get; set; } = "Active";
}

public sealed class CertificationForm
{
    public int? CertificationID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Crew member")] public int CrewID { get; set; }
    [Required, StringLength(120), Display(Name = "Certification name")] public string CertificationName { get; set; } = string.Empty;
    [DataType(DataType.Date), Display(Name = "Issue date")] public DateTime IssueDate { get; set; }
    [DataType(DataType.Date), Display(Name = "Expiry date")] public DateTime ExpiryDate { get; set; }
}

public sealed class CrewAssignmentForm
{
    [Range(1, int.MaxValue), Display(Name = "Crew member")] public int CrewID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Voyage")] public int VoyageID { get; set; }
    [Required, StringLength(80), Display(Name = "Role")] public string Role { get; set; } = string.Empty;
    [DataType(DataType.Date), Display(Name = "Assignment date")] public DateTime AssignedOn { get; set; }
    [Range(typeof(decimal), "0", "99999", ParseLimitsInInvariantCulture = true), Display(Name = "Work hours")] public decimal HoursWorked { get; set; }
}

public sealed class WorkHourForm
{
    [Range(1, int.MaxValue), Display(Name = "Crew member")] public int CrewID { get; set; }
    [Range(1, int.MaxValue), Display(Name = "Voyage")] public int VoyageID { get; set; }
    [Range(typeof(decimal), "0", "99999", ParseLimitsInInvariantCulture = true), Display(Name = "Work hours")] public decimal HoursWorked { get; set; }
}

public sealed class VoyageSearchForm
{
    public int? OriginPortID { get; set; }
    public int? DestinationPortID { get; set; }
    [DataType(DataType.Date), Display(Name = "Departure date")] public DateTime? DepartureOn { get; set; }
}
