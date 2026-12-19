namespace ShipCompany.Domain.Entities;

public class CargoClaim
{
    public int ClaimId { get; set; }
    public int CustomerId { get; set; }
    public int ShipmentId { get; set; }
    public int? ResolvedByAdminID { get; set; }
    public string ClaimType { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ClaimDate { get; set; }
    public string Status { get; set; } = "Open";
    public string? Resolution { get; set; }
    public DateTime? ResolvedOn { get; set; }
}
