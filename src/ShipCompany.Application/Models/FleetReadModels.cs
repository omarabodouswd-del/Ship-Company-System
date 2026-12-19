namespace ShipCompany.Application.Models;

public sealed record VesselListRow(
    int VesselId,
    string Name,
    string IMOCode,
    string VesselTypeName,
    string HomePortName,
    decimal CapacityTons,
    decimal CapacityVolumeM3,
    int BuildYear,
    string Status);

public sealed record RouteListRow(
    int RouteId,
    string Name,
    string OriginPort,
    string DestinationPort,
    decimal DistanceNauticalMiles,
    int EstimatedDurationHours,
    bool IsActive);

public sealed record RouteStopRow(int RouteStopId, int RouteId, string PortName, int StopOrder);

public sealed record VoyageScheduleRow(
    int VoyageId,
    string VoyageCode,
    string VesselName,
    string RouteName,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string Status);

public sealed record AssignmentRow(
    int VoyageAssignmentId,
    int VoyageId,
    string VoyageCode,
    string CrewMemberName,
    string AssignedRole,
    DateTime AssignmentStart,
    DateTime AssignmentEnd);
