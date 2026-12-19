namespace ShipCompany.Domain.Entities;

public class CargoClaim
{
    public int CargoClaimId { get; set; }
    public string ClaimCode { get; set; } = string.Empty;
    public int ShipmentId { get; set; }
    public DateTime ClaimDate { get; set; }
    public decimal ClaimAmount { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Status { get; set; } = "Submitted";
    public DateTime? ResolutionDate { get; set; }
}
