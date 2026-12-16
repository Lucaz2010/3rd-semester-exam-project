using Infrastructure.Entities;
using Service.DTOs;

namespace Service;

public static class HolidayCalculator
{
    public const double FullTimeWeeklyHours = 37;

    public static double WeeklyHours(User user)
    {
        return user.MondayHours + user.TuesdayHours + user.WednesdayHours + user.ThursdayHours + user.FridayHours;
    }

    // How many hours a day off costs: the user's hours for that weekday, 0 on weekends and public holidays
    public static double HoursForDay(User user, DateTime day, List<DateTime> publicHolidays)
    {
        if (publicHolidays.Contains(day.Date))
            return 0;

        return day.DayOfWeek switch
        {
            DayOfWeek.Monday => user.MondayHours,
            DayOfWeek.Tuesday => user.TuesdayHours,
            DayOfWeek.Wednesday => user.WednesdayHours,
            DayOfWeek.Thursday => user.ThursdayHours,
            DayOfWeek.Friday => user.FridayHours,
            _ => 0
        };
    }

    public static double HoursForPeriod(User user, DateTime start, DateTime end, List<DateTime> publicHolidays)
    {
        double hours = 0;
        for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
            hours += HoursForDay(user, day, publicHolidays);
        return hours;
    }

    public static int WorkingDays(User user, DateTime start, DateTime end, List<DateTime> publicHolidays)
    {
        var days = 0;
        for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
        {
            if (HoursForDay(user, day, publicHolidays) > 0)
                days++;
        }
        return days;
    }

    // How much of a month the person was employed: 1 = whole month, 0.5 = half the month
    public static double MonthFraction(User user, DateTime month)
    {
        var firstDay = month;
        var lastDay = LastDayOf(month);

        if (user.EmploymentStart.Date > firstDay)
            firstDay = user.EmploymentStart.Date;

        if (user.EmploymentEnd != null && user.EmploymentEnd.Value.Date < lastDay)
            lastDay = user.EmploymentEnd.Value.Date;

        if (lastDay < firstDay)
            return 0;

        var daysEmployed = (lastDay - firstDay).Days + 1;
        var daysInMonth = DateTime.DaysInMonth(month.Year, month.Month);
        return (double)daysEmployed / daysInMonth;
    }

    public static double MonthsEarned(User user, DateTime from, DateTime to)
    {
        double months = 0;
        var month = FirstDayOf(from);

        while (LastDayOf(month) <= to)
        {
            months += MonthFraction(user, month);
            month = month.AddMonths(1);
        }

        return months;
    }

    public static double Earned(User user, DateTime from, DateTime to, HolidayRules rules, string key)
    {
        double earned = 0;
        var month = FirstDayOf(from);

        // Go month by month. Holiday is earned when a month is finished.
        while (LastDayOf(month) <= to)
        {
            // Part of the month employed × the rule value that applied in that month
            earned += MonthFraction(user, month) * rules.Get(key, month);
            month = month.AddMonths(1);
        }

        return earned;
    }

    public static List<HolidayPeriodDto> GetPeriods(User user, DateTime asOf, HolidayRules rules)
    {
        var periods = new List<HolidayPeriodDto>();
        periods.AddRange(Weeks1To5Periods(user, asOf, rules));
        periods.AddRange(Week6Periods(user, asOf, rules));
        return periods;
    }

    // Weeks 1-5: earned 1 Sep - 31 Aug, can be used until 31 Dec the year after
    private static List<HolidayPeriodDto> Weeks1To5Periods(User user, DateTime asOf, HolidayRules rules)
    {
        var periods = new List<HolidayPeriodDto>();

        for (var year = HolidayYearOf(user.EmploymentStart); year <= HolidayYearOf(asOf); year++)
        {
            var earnedFrom = new DateTime(year, 9, 1);
            var earnedTo = new DateTime(year + 1, 8, 31);

            // Count until the period ends, or until asOf if the period is not over yet
            var countUntil = Earliest(earnedTo, asOf);
            var days = Earned(user, earnedFrom, countUntil, rules, RuleKeys.Weeks1To5DaysPerMonth);

            // Days -> hours with the user's own average day (37 h / 5 = 7.4 h full time)
            var hoursPerDay = WeeklyHours(user) / 5;

            periods.Add(new HolidayPeriodDto
            {
                Account = HolidayAccounts.Weeks1To5,
                EarnedFrom = earnedFrom,
                EarnedTo = earnedTo,
                UsableFrom = earnedFrom,
                UsableTo = new DateTime(year + 1, 12, 31),
                EarnedHours = Math.Round(days * hoursPerDay, 2)
            });
        }

        return periods;
    }

    // Week 6: earned 1 Jan - 31 Dec, can be used 1 May next year - 30 April the year after
    private static List<HolidayPeriodDto> Week6Periods(User user, DateTime asOf, HolidayRules rules)
    {
        var periods = new List<HolidayPeriodDto>();

        for (var year = user.EmploymentStart.Year; year <= asOf.Year; year++)
        {
            var earnedFrom = new DateTime(year, 1, 1);
            var earnedTo = new DateTime(year, 12, 31);

            var countUntil = Earliest(earnedTo, asOf);
            var fullTimeHours = Earned(user, earnedFrom, countUntil, rules, RuleKeys.Week6HoursPerMonth);

            // The rule is for full time (37 h/week), part time gets a proportional share
            var partTimeShare = WeeklyHours(user) / FullTimeWeeklyHours;

            periods.Add(new HolidayPeriodDto
            {
                Account = HolidayAccounts.Week6,
                EarnedFrom = earnedFrom,
                EarnedTo = earnedTo,
                UsableFrom = new DateTime(year + 1, 5, 1),
                UsableTo = new DateTime(year + 2, 4, 30),
                EarnedHours = Math.Round(fullTimeHours * partTimeShare, 2)
            });
        }

        return periods;
    }

    // Takes the hours of each request from the oldest period first, so the oldest holiday is used before it expires
    public static void SubtractUsedHours(User user, List<HolidayPeriodDto> periods, List<HolidayRequest> requests,
        List<DateTime> publicHolidays)
    {
        foreach (var request in requests.OrderBy(r => r.StartDate))
        {
            var hoursLeft = HoursForPeriod(user, request.StartDate, request.EndDate, publicHolidays);

            // Periods of the same account that can be used on the day the holiday starts, oldest first
            var usablePeriods = periods
                .Where(p => p.Account == request.Account
                            && p.UsableFrom <= request.StartDate
                            && p.UsableTo >= request.StartDate)
                .OrderBy(p => p.EarnedFrom)
                .ToList();

            foreach (var period in usablePeriods)
            {
                var available = Math.Max(0, period.RemainingHours);
                var take = Math.Min(hoursLeft, available);
                period.UsedHours += take;
                hoursLeft -= take;
            }

            // If there were not enough hours, the rest goes on the newest period (balance becomes negative)
            if (hoursLeft > 0 && usablePeriods.Count > 0)
                usablePeriods.Last().UsedHours += hoursLeft;
        }
    }

    // A payout belongs to one exact period: same account and same start of earning
    public static void SubtractPayouts(List<HolidayPeriodDto> periods, List<Payout> payouts)
    {
        foreach (var payout in payouts)
        {
            var period = periods.FirstOrDefault(p => p.Account == payout.Account
                                                     && p.EarnedFrom == payout.PeriodEarnedFrom.Date);
            if (period != null)
                period.PaidOutHours += payout.Hours;
        }
    }

    public static double AvailableHours(List<HolidayPeriodDto> periods, string account, DateTime date)
    {
        return periods
            .Where(p => p.Account == account && p.UsableFrom <= date && p.UsableTo >= date)
            .Sum(p => Math.Max(0, p.RemainingHours));
    }

    // Main holiday = at least 15 working days between May and September (the numbers are rule parameters)
    public static bool IsMainHoliday(User user, DateTime start, DateTime end, List<DateTime> publicHolidays,
        HolidayRules rules)
    {
        var minimumDays = rules.Get(RuleKeys.MainHolidayDays, start);
        var firstMonth = rules.Get(RuleKeys.MainHolidayFirstMonth, start);
        var lastMonth = rules.Get(RuleKeys.MainHolidayLastMonth, start);

        var inWindow = start.Month >= firstMonth && end.Month <= lastMonth && start.Year == end.Year;
        return inWindow && WorkingDays(user, start, end, publicHolidays) >= minimumDays;
    }

    // The holiday year starts 1 September: from September it is this year's, before September last year's
    private static int HolidayYearOf(DateTime date)
    {
        if (date.Month >= 9)
            return date.Year;
        return date.Year - 1;
    }

    private static DateTime FirstDayOf(DateTime date)
    {
        return new DateTime(date.Year, date.Month, 1);
    }

    private static DateTime LastDayOf(DateTime month)
    {
        return FirstDayOf(month).AddMonths(1).AddDays(-1);
    }

    private static DateTime Earliest(DateTime a, DateTime b)
    {
        return a < b ? a : b;
    }
}
