namespace ShipCompany.Domain.Entities;

public class VesselCertificate
{
    public int CertificateId { get; set; }
    public int VesselId { get; set; }
    public string CertificateType { get; set; } = string.Empty;
    public string? Insurer { get; set; }
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}
