namespace ShipCompany.Domain.Entities;

public class Admin
{
    public int UserId { get; set; }
    public bool IsFirstAdmin { get; set; }
    public DateTime CreatedOn { get; set; }
    public int? CreatedByAdminID { get; set; }
}
