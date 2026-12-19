namespace ShipCompany.Domain.Entities;

public class WorkHour
{
    public int WorkHourId { get; set; }
    public int CrewMemberId { get; set; }
    public DateTime WorkDate { get; set; }
    public decimal HoursWorked { get; set; }
    public string? TaskDescription { get; set; }
}
