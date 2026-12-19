namespace ShipCompany.Domain.Entities;

public class VesselType
{
    public int VesselTypeId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
}
