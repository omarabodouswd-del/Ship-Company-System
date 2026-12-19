namespace ShipCompany.Domain.Entities;

public class CrewCertification
{
    public int CrewCertificationId { get; set; }
    public int CrewMemberId { get; set; }
    public string CertificationName { get; set; } = string.Empty;
    public string CertificationCode { get; set; } = string.Empty;
    public string IssuingAuthority { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}
