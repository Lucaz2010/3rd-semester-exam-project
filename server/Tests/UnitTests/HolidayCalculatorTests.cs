using Infrastructure.Entities;
using Service;

namespace UnitTests;

public class HolidayCalculatorTests
{
    private readonly List<DateTime> _publicHolidays = [new DateTime(2026, 12, 24)];
    private static readonly HolidayRules Rules = new(HolidayRules.Defaults());

    private static User FullTimeUser(DateTime? start = null) => new()
    {
        UserId = Guid.NewGuid(),
        Username = "employee",
        EmploymentStart = start ?? new DateTime(2020, 1, 1)
    };

    [Fact]
    public void HoursForDay_Friday_Costs7Hours()
    {
        Assert.Equal(7, HolidayCalculator.HoursForDay(FullTimeUser(), new DateTime(2026, 11, 20), _publicHolidays));
    }

    [Fact]
    public void HoursForDay_Tuesday_Costs7AndAHalfHours()
    {
        Assert.Equal(7.5, HolidayCalculator.HoursForDay(FullTimeUser(), new DateTime(2026, 11, 17), _publicHolidays));
    }

    [Theory]
    [InlineData("2026-11-21")]
    [InlineData("2026-11-22")]
    [InlineData("2026-12-24")]
    public void HoursForDay_WeekendOrPublicHoliday_CostsNothing(string date)
    {
        Assert.Equal(0, HolidayCalculator.HoursForDay(FullTimeUser(), DateTime.Parse(date), _publicHolidays));
    }

    [Fact]
    public void HoursForPeriod_FullWeek_Costs37Hours()
    {
        var hours = HolidayCalculator.HoursForPeriod(FullTimeUser(),
            new DateTime(2026, 11, 16), new DateTime(2026, 11, 22), _publicHolidays);

        Assert.Equal(37, hours);
    }

    [Fact]
    public void GetPeriods_FullYear_Earns25DaysForWeeks1To5()
    {
        var periods = HolidayCalculator.GetPeriods(FullTimeUser(), new DateTime(2026, 8, 31), Rules);

        var period = periods.Single(p => p.Account == HolidayAccounts.Weeks1To5 && p.EarnedFrom == new DateTime(2025, 9, 1));
        Assert.Equal(184.7, period.EarnedHours);
        Assert.Equal(new DateTime(2026, 12, 31), period.UsableTo);
    }

    [Fact]
    public void GetPeriods_FullYear_Earns37HoursForWeek6()
    {
        var periods = HolidayCalculator.GetPeriods(FullTimeUser(), new DateTime(2026, 12, 15), Rules);

        var period = periods.Single(p => p.Account == HolidayAccounts.Week6 && p.EarnedFrom == new DateTime(2025, 1, 1));
        Assert.Equal(37, period.EarnedHours);
    }

    [Fact]
    public void GetPeriods_Week6EarnedIn2026_UsableFromMay2027ToApril2028()
    {
        var periods = HolidayCalculator.GetPeriods(FullTimeUser(), new DateTime(2026, 12, 15), Rules);

        var period = periods.Single(p => p.Account == HolidayAccounts.Week6 && p.EarnedFrom == new DateTime(2026, 1, 1));
        Assert.Equal(new DateTime(2027, 5, 1), period.UsableFrom);
        Assert.Equal(new DateTime(2028, 4, 30), period.UsableTo);
    }

    [Fact]
    public void MonthsEarned_StartMidMonth_EarnsOnlyForDaysWorked()
    {
        var user = FullTimeUser(new DateTime(2026, 11, 16));

        var months = HolidayCalculator.MonthsEarned(user, new DateTime(2026, 11, 1), new DateTime(2026, 11, 30));

        Assert.Equal(0.5, months);
    }

    [Fact]
    public void MonthsEarned_LeavesMidMonth_StopsEarningAtEndDate()
    {
        var user = FullTimeUser();
        user.EmploymentEnd = new DateTime(2026, 10, 15);

        var months = HolidayCalculator.MonthsEarned(user, new DateTime(2026, 9, 1), new DateTime(2026, 12, 31));

        Assert.Equal(1 + 15 / 31.0, months, 3);
    }

    [Fact]
    public void MonthsEarned_MonthNotFinished_EarnsNothing()
    {
        var months = HolidayCalculator.MonthsEarned(FullTimeUser(), new DateTime(2026, 12, 1), new DateTime(2026, 12, 15));

        Assert.Equal(0, months);
    }

    [Fact]
    public void GetPeriods_PartTime_EarnsLess()
    {
        var user = FullTimeUser(new DateTime(2026, 9, 1));
        user.ThursdayHours = 0;
        user.FridayHours = 0;

        var periods = HolidayCalculator.GetPeriods(user, new DateTime(2026, 9, 30), Rules);

        var period = periods.Single(p => p.Account == HolidayAccounts.Weeks1To5);
        Assert.Equal(9.36, period.EarnedHours);
    }

    [Fact]
    public void SubtractUsedHours_ApprovedWeek_ReducesBalance()
    {
        var user = FullTimeUser();
        var periods = HolidayCalculator.GetPeriods(user, new DateTime(2026, 11, 30), Rules);
        var request = new HolidayRequest
        {
            StartDate = new DateTime(2026, 11, 16),
            EndDate = new DateTime(2026, 11, 20),
            Account = HolidayAccounts.Weeks1To5,
            Status = HolidayStatus.Approved
        };

        var before = HolidayCalculator.AvailableHours(periods, HolidayAccounts.Weeks1To5, request.StartDate);
        HolidayCalculator.SubtractUsedHours(user, periods, [request], _publicHolidays);
        var after = HolidayCalculator.AvailableHours(periods, HolidayAccounts.Weeks1To5, request.StartDate);

        Assert.Equal(37, before - after, 2);
    }

    [Fact]
    public void SubtractPayouts_PaidOutHours_AreNotAvailableAnymore()
    {
        var periods = HolidayCalculator.GetPeriods(FullTimeUser(), new DateTime(2026, 11, 30), Rules);
        var period = periods.Single(p => p.Account == HolidayAccounts.Weeks1To5 && p.EarnedFrom == new DateTime(2025, 9, 1));
        var payout = new Payout
        {
            Account = HolidayAccounts.Weeks1To5,
            PeriodEarnedFrom = new DateTime(2025, 9, 1),
            Hours = 37
        };

        HolidayCalculator.SubtractPayouts(periods, [payout]);

        Assert.Equal(37, period.PaidOutHours);
        Assert.Equal(184.7 - 37, period.RemainingHours, 2);
    }

    [Fact]
    public void IsMainHoliday_ThreeWeeksInJuly_IsTrue()
    {
        Assert.True(HolidayCalculator.IsMainHoliday(FullTimeUser(),
            new DateTime(2027, 7, 5), new DateTime(2027, 7, 23), _publicHolidays, Rules));
    }

    [Fact]
    public void IsMainHoliday_OneWeekInJuly_IsFalse()
    {
        Assert.False(HolidayCalculator.IsMainHoliday(FullTimeUser(),
            new DateTime(2027, 7, 5), new DateTime(2027, 7, 9), _publicHolidays, Rules));
    }
}
