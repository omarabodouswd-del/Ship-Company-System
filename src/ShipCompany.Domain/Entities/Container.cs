namespace ShipCompany.Domain.Entities;

public class Container
{
    public int ContainerId { get; set; }
    public string ContainerCode { get; set; } = string.Empty;
    public string ContainerType { get; set; } = string.Empty;
    public decimal MaxWeightTons { get; set; }
    public string Status { get; set; } = "Empty";
    public int? CurrentShipmentId { get; set; }
}
