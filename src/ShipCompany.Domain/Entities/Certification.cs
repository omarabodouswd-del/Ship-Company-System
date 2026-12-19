namespace ShipCompany.Domain.Entities;

public class Certification
{
    public int CertificationId { get; set; }
    public int CrewMemberId { get; set; }
    public string CertificationName { get; set; } = string.Empty;
    public DateTime IssueDate { get; set; }
    public DateTime ExpiryDate { get; set; }
}
