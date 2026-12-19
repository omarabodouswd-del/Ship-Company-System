namespace ShipCompany.Domain.Entities;

public class Vessel
{
    public int VesselId { get; set; }
    public string IMOCode { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal CapacityTons { get; set; }
    public decimal CapacityVolumeM3 { get; set; }
    public int BuildYear { get; set; }
    public string Status { get; set; } = "Active";
    public int VesselTypeId { get; set; }
    public int RegisteredByAdminID { get; set; }
    public DateTime RegisteredOn { get; set; }
}
