namespace Infrastructure.Entities;

using LinqToDB.Mapping;

[Table("payouts")]
public class Payout
{
    [PrimaryKey]
    public Guid PayoutId { get; set; }

    [Column, NotNull]
    public Guid UserId { get; set; }

    [Column, NotNull]
    public string Account { get; set; } = "";

    [Column, NotNull]
    public DateTime PeriodEarnedFrom { get; set; }

    [Column, NotNull]
    public double Hours { get; set; }

    [Column, NotNull]
    public string Reason { get; set; } = "";

    [Column, NotNull]
    public Guid RegisteredBy { get; set; }

    [Column, NotNull]
    public DateTime CreatedAt { get; set; }
}

public static class PayoutReasons
{
    public const string Leaving = "Leaving the company";
    public const string FifthWeekNotTaken = "5th week not taken or transferred";
    public const string Week6NotUsed = "Week 6 not used by 30 April";
    public const string HolidayObstacle = "Holiday obstacle (illness, parental leave)";
}
