namespace ShipCompany.Application.Models;

public sealed record ShipmentListRow(
    int ShipmentId,
    int BookingId,
    string CustomerName,
    int VoyageId,
    string CargoType,
    decimal Weight,
    decimal Volume,
    int ContainerCount,
    string Status,
    string CustomsStatus,
    string? CustomsDocument,
    string HandledByAgentName,
    DateTime HandledOn);

public sealed record ContainerListRow(
    int ContainerId,
    string ContainerNumber,
    string Size,
    string ContainerType,
    string Status,
    string? YardLocation,
    int? ShipmentId,
    string? ShipmentLabel,
    DateTime? AssignedOn);

public sealed record InvoiceListRow(
    int InvoiceId,
    int BookingId,
    string CustomerName,
    decimal Amount,
    DateTime IssueDate,
    DateTime DueDate,
    string PaymentStatus,
    string? PaymentMethod,
    DateTime? PaymentDate)
{
    public bool IsOverdue => PaymentStatus != "Paid" && PaymentStatus != "Overdue" && DueDate.Date < DateTime.UtcNow.Date;
}

public sealed record ClaimListRow(
    int ClaimId,
    int CustomerId,
    string CustomerName,
    int ShipmentId,
    string ClaimType,
    DateTime ClaimDate,
    string? Description,
    string Status,
    string? Resolution,
    DateTime? ResolvedOn);
