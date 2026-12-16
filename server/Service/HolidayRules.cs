using Infrastructure.Entities;

namespace Service;

public class HolidayRules(List<RuleParameter> parameters)
{
    public double Get(string key, DateTime date)
    {
        var parameter = parameters
            .Where(p => p.Key == key && p.EffectiveFrom <= date)
            .OrderByDescending(p => p.EffectiveFrom)
            .FirstOrDefault();

        return parameter?.Value ?? throw new InvalidOperationException($"No value for {key} on {date:yyyy-MM-dd}.");
    }

    public static List<RuleParameter> Defaults()
    {
        var from = new DateTime(2000, 1, 1);
        return
        [
            Create(RuleKeys.Weeks1To5DaysPerMonth, 2.08, from),
            Create(RuleKeys.Week6HoursPerMonth, 3.083, from),
            Create(RuleKeys.NoticeMonthsOther, 1, from),
            Create(RuleKeys.NoticeMonthsMainHoliday, 3, from)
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
