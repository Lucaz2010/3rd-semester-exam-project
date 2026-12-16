using Infrastructure.Entities;
using Service;

namespace UnitTests;

public class HolidayRulesTests
{
    private static HolidayRules RulesWithNewRateFrom2026()
    {
        var parameters = HolidayRules.Defaults();
        parameters.Add(HolidayRules.Create(RuleKeys.Weeks1To5DaysPerMonth, 2.5, new DateTime(2026, 1, 1)));
        return new HolidayRules(parameters);
    }

    private static User FullTimeUser() => new()
    {
        UserId = Guid.NewGuid(),
        Username = "employee",
        EmploymentStart = new DateTime(2020, 1, 1)
    };

    [Fact]
    public void Get_ReturnsValueThatWasValidOnTheDate()
    {
        var rules = RulesWithNewRateFrom2026();

        Assert.Equal(2.08, rules.Get(RuleKeys.Weeks1To5DaysPerMonth, new DateTime(2025, 12, 31)));
        Assert.Equal(2.5, rules.Get(RuleKeys.Weeks1To5DaysPerMonth, new DateTime(2026, 1, 1)));
    }

    [Fact]
    public void Get_NoValueBeforeFirstDate_Throws()
    {
        var rules = new HolidayRules(HolidayRules.Defaults());

        Assert.Throws<InvalidOperationException>(() => rules.Get(RuleKeys.Weeks1To5DaysPerMonth, new DateTime(1999, 1, 1)));
    }

    [Fact]
    public void GetPeriods_NewRate_OnlyChangesMonthsFromItsDate()
    {
        var periods = HolidayCalculator.GetPeriods(FullTimeUser(), new DateTime(2026, 8, 31), RulesWithNewRateFrom2026());

        var period = periods.Single(p => p.Account == HolidayAccounts.Weeks1To5 && p.EarnedFrom == new DateTime(2025, 9, 1));
        Assert.Equal(Math.Round((4 * 2.08 + 8 * 2.5) * 7.4, 2), period.EarnedHours);
    }

    [Fact]
    public void IsMainHoliday_MinimumDaysChangedTo10_TwoWeeksBecomeMainHoliday()
    {
        var parameters = HolidayRules.Defaults();
        parameters.Add(HolidayRules.Create(RuleKeys.MainHolidayDays, 10, new DateTime(2027, 1, 1)));
        var rules = new HolidayRules(parameters);
        var twoWeeksStart = new DateTime(2027, 7, 5);
        var twoWeeksEnd = new DateTime(2027, 7, 16);

        var before = HolidayCalculator.IsMainHoliday(FullTimeUser(), twoWeeksStart, twoWeeksEnd, [],
            new HolidayRules(HolidayRules.Defaults()));
        var after = HolidayCalculator.IsMainHoliday(FullTimeUser(), twoWeeksStart, twoWeeksEnd, [], rules);

        Assert.False(before);
        Assert.True(after);
    }

    [Fact]
    public void GetPeriods_NewRate_DoesNotChangeOlderPeriods()
    {
        var periods = HolidayCalculator.GetPeriods(FullTimeUser(), new DateTime(2026, 8, 31), RulesWithNewRateFrom2026());

        var oldPeriod = periods.Single(p => p.Account == HolidayAccounts.Weeks1To5 && p.EarnedFrom == new DateTime(2024, 9, 1));
        Assert.Equal(184.7, oldPeriod.EarnedHours);
    }
}
