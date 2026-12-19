namespace ShipCompany.Domain.Entities;

public class VesselCertificate
{
    public int VesselCertificateId { get; set; }
    public int VesselId { get; set; }
    public string CertificateName { get; set; } = string.Empty;
    public string CertificateCode { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}
