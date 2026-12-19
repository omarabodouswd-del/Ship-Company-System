namespace ShipCompany.Application.Models;

public sealed record ShipmentListRow(
    int ShipmentId,
    string ShipmentCode,
    int BookingId,
    string BookingCode,
    string VoyageCode,
    string CustomerName,
    string? Description,
    decimal WeightTons,
    decimal VolumeM3,
    string Status);

public sealed record ContainerListRow(
    int ContainerId,
    string ContainerCode,
    string ContainerType,
    decimal MaxWeightTons,
    string Status,
    string? CurrentShipmentCode);

public sealed record InvoiceListRow(
    int InvoiceId,
    string InvoiceCode,
    string BookingCode,
    string CustomerName,
    DateTime IssueDate,
    DateTime DueDate,
    decimal TotalAmount,
    decimal PaidAmount,
    string Currency,
    string Status)
{
    public decimal OutstandingAmount => TotalAmount - PaidAmount;
}

public sealed record PaymentListRow(
    int PaymentId,
    string PaymentCode,
    string InvoiceCode,
    DateTime PaymentDate,
    decimal Amount,
    string Method,
    string? Reference);

public sealed record ClaimListRow(
    int CargoClaimId,
    string ClaimCode,
    string ShipmentCode,
    DateTime ClaimDate,
    decimal ClaimAmount,
    string Description,
    string Status,
    DateTime? ResolutionDate);
