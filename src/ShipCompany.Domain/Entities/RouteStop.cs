namespace ShipCompany.Domain.Entities;

public class RouteStop
{
    public int RouteStopId { get; set; }
    public int RouteId { get; set; }
    public int PortId { get; set; }
    public int StopOrder { get; set; }
}
