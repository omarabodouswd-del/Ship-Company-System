namespace ShipCompany.Application.Models;

public sealed record VoyageListRow(
    int VoyageId,
    string VesselName,
    string RouteName,
    string OriginPort,
    string DestinationPort,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string Status,
    bool DepartureApproved,
    decimal CapacityTons,
    decimal CapacityVolumeM3,
    decimal BookedTons,
    decimal BookedVolumeM3)
{
    public decimal RemainingTons => CapacityTons - BookedTons;
    public decimal RemainingVolumeM3 => CapacityVolumeM3 - BookedVolumeM3;
    public bool IsBookable => Status == "Scheduled" && RemainingTons > 0 && RemainingVolumeM3 > 0;
}

public sealed record BookingListRow(
    int BookingId,
    int CustomerId,
    string CustomerName,
    int VoyageId,
    string VesselName,
    string RouteName,
    DateTime BookingDate,
    DateTime CutoffDate,
    string Status,
    decimal CancellationFee,
    DateTime BookedOn)
{
    public bool CanCancel => Status is "Pending" or "Confirmed";
}
