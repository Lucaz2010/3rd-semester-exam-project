namespace Infrastructure.Entities;

using LinqToDB.Mapping;

[Table("rule_parameters")]
public class RuleParameter
{
    [PrimaryKey]
    public Guid RuleParameterId { get; set; }

    [Column, NotNull]
    public string Key { get; set; } = "";

    [Column, NotNull]
    public double Value { get; set; }

    [Column, NotNull]
    public DateTime EffectiveFrom { get; set; }

    [Column, NotNull]
    public DateTime CreatedAt { get; set; }
}

public static class RuleKeys
{
    public const string Weeks1To5DaysPerMonth = "Weeks1To5DaysPerMonth";
    public const string Week6HoursPerMonth = "Week6HoursPerMonth";
    public const string NoticeMonthsOther = "NoticeMonthsOther";
    public const string NoticeMonthsMainHoliday = "NoticeMonthsMainHoliday";
    public const string MainHolidayDays = "MainHolidayDays";
    public const string MainHolidayFirstMonth = "MainHolidayFirstMonth";
    public const string MainHolidayLastMonth = "MainHolidayLastMonth";
}
