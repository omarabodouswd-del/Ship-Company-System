namespace ShipCompany.Application.Models;

public sealed record VesselListRow(
    int VesselId,
    string Name,
    string IMOCode,
    string VesselTypeName,
    decimal CapacityTons,
    decimal CapacityVolumeM3,
    int BuildYear,
    string Status,
    string RegisteredByName,
    DateTime RegisteredOn);

public sealed record RouteListRow(
    int RouteId,
    string Name,
    string OriginPort,
    string DestinationPort,
    decimal DistanceNauticalMiles);

public sealed record RouteStopRow(int RouteId, int PortId, string PortName, int StopOrder);

public sealed record VoyageScheduleRow(
    int VoyageId,
    string VesselName,
    string RouteName,
    DateTime DepartureDate,
    DateTime ArrivalDate,
    string Status,
    bool DepartureApproved);

public sealed record AssignmentRow(
    int CrewMemberId,
    int VoyageId,
    string CrewName,
    string Role,
    DateTime AssignedOn,
    decimal HoursWorked);
