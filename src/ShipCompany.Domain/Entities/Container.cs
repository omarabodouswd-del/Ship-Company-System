namespace ShipCompany.Domain.Entities;

public class Container
{
    public int ContainerId { get; set; }
    public int? ShipmentId { get; set; }
    public string ContainerNumber { get; set; } = string.Empty;
    public string Size { get; set; } = "20ft";
    public string ContainerType { get; set; } = "Dry";
    public string Status { get; set; } = "At Yard";
    public string? YardLocation { get; set; }
    public DateTime? AssignedOn { get; set; }
}
