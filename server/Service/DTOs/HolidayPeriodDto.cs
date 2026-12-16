namespace Service.DTOs;

public class HolidayPeriodDto
{
    public string Account { get; set; } = "";
    public DateTime EarnedFrom { get; set; }
    public DateTime EarnedTo { get; set; }
    public DateTime UsableFrom { get; set; }
    public DateTime UsableTo { get; set; }
    public double EarnedHours { get; set; }
    public double UsedHours { get; set; }
    public double PaidOutHours { get; set; }
    public double RemainingHours => Math.Round(EarnedHours - UsedHours - PaidOutHours, 2);
}
