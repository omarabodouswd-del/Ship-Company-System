namespace ShipCompany.Domain.Entities;

public class Vessel
{
    public int VesselId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string IMOCode { get; set; } = string.Empty;
    public int VesselTypeId { get; set; }
    public decimal CapacityTons { get; set; }
    public decimal CapacityVolumeM3 { get; set; }
    public int BuildYear { get; set; }
    public string Status { get; set; } = "Active";
    public int HomePortId { get; set; }
}
