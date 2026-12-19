namespace ShipCompany.Domain.Entities;

public class Route
{
    public int RouteId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal DistanceNauticalMiles { get; set; }
    public int OriginPortId { get; set; }
    public int DestinationPortId { get; set; }
    public int DefinedByAdminID { get; set; }
}
