using Infrastructure.Entities;

namespace Service;

public class HolidayRules(List<RuleParameter> parameters)
{
    // The value of a rule on a date = the newest value that had started on that date
    public double Get(string key, DateTime date)
    {
        var parameter = parameters
            .Where(p => p.Key == key && p.EffectiveFrom <= date)
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefault();

        if (parameter == null)
            throw new InvalidOperationException($"No value for {key} on {date:yyyy-MM-dd}.");

        return parameter.Value;
    }

    public static List<RuleParameter> Defaults()
    {
        var from = new DateTime(2000, 1, 1);
        return
        [
            Create(RuleKeys.Weeks1To5DaysPerMonth, 2.08, from),
            Create(RuleKeys.Week6HoursPerMonth, 3.083, from),
            Create(RuleKeys.NoticeMonthsOther, 1, from),
            Create(RuleKeys.NoticeMonthsMainHoliday, 3, from),
            Create(RuleKeys.MainHolidayDays, 15, from),
            Create(RuleKeys.MainHolidayFirstMonth, 5, from),
            Create(RuleKeys.MainHolidayLastMonth, 9, from)
        ];
    }

    public static RuleParameter Create(string key, double value, DateTime effectiveFrom)
    {
        return new RuleParameter
        {
            RuleParameterId = Guid.NewGuid(),
            Key = key,
            Value = value,
            EffectiveFrom = effectiveFrom.Date,
            CreatedAt = DateTime.Now
        };
    }
}
