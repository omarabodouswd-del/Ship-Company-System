namespace ShipCompany.Application.Models;

public sealed record VoyageListRow(
    int VoyageId,
    string VoyageCode,
    string VesselName,
    string RouteName,
    string OriginPort,
    string DestinationPort,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string Status,
    decimal CapacityTons,
    decimal CapacityVolumeM3,
    decimal BookedTons,
    decimal BookedVolumeM3)
{
    public decimal RemainingTons => CapacityTons - BookedTons;
    public decimal RemainingVolumeM3 => CapacityVolumeM3 - BookedVolumeM3;
    public bool IsBookable => (Status == "Scheduled" || Status == "Loading") && RemainingTons > 0 && RemainingVolumeM3 > 0;
}

public sealed record BookingListRow(
    int BookingId,
    string BookingCode,
    string CustomerName,
    string VoyageCode,
    string VesselName,
    DateTime BookingDate,
    decimal TotalWeightTons,
    decimal TotalVolumeM3,
    string Status,
    string? Notes)
{
    public bool CanCancel => Status is "Pending" or "Confirmed" or "Loading";
}
