using Infrastructure.Entities;
using Service.DTOs;

namespace Service;

public static class HolidayCalculator
{
    public const double Weeks1To5DaysPerMonth = 2.08;
    public const double Week6HoursPerMonth = 3.083;
    public const double FullTimeWeeklyHours = 37;

    public static double WeeklyHours(User user)
    {
        return user.MondayHours + user.TuesdayHours + user.WednesdayHours + user.ThursdayHours + user.FridayHours;
    }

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
            if (HoursForDay(user, day, publicHolidays) > 0)
                days++;
        return days;
    }

    public static double MonthsEarned(User user, DateTime from, DateTime to)
    {
        double months = 0;
        for (var month = new DateTime(from.Year, from.Month, 1); month <= to; month = month.AddMonths(1))
        {
            var monthEnd = month.AddMonths(1).AddDays(-1);
            if (monthEnd > to)
                break;

            var first = user.EmploymentStart.Date > month ? user.EmploymentStart.Date : month;
            var last = user.EmploymentEnd != null && user.EmploymentEnd.Value.Date < monthEnd
                ? user.EmploymentEnd.Value.Date
                : monthEnd;
            if (last < first)
                continue;

            months += ((last - first).Days + 1) / (double)DateTime.DaysInMonth(month.Year, month.Month);
        }
        return months;
    }

    public static List<HolidayPeriodDto> GetPeriods(User user, DateTime asOf)
    {
        var periods = new List<HolidayPeriodDto>();
        var start = user.EmploymentStart.Date;

        var firstYear = start.Month >= 9 ? start.Year : start.Year - 1;
        var lastYear = asOf.Month >= 9 ? asOf.Year : asOf.Year - 1;
        for (var year = firstYear; year <= lastYear; year++)
        {
            var earnedFrom = new DateTime(year, 9, 1);
            var earnedTo = new DateTime(year + 1, 8, 31);
            var months = MonthsEarned(user, earnedFrom, earnedTo < asOf ? earnedTo : asOf);
            periods.Add(new HolidayPeriodDto
            {
                Account = HolidayAccounts.Weeks1To5,
                EarnedFrom = earnedFrom,
                EarnedTo = earnedTo,
                UsableFrom = earnedFrom,
                UsableTo = new DateTime(year + 1, 12, 31),
                EarnedHours = Math.Round(months * Weeks1To5DaysPerMonth * WeeklyHours(user) / 5, 2)
            });
        }

        for (var year = start.Year; year <= asOf.Year; year++)
        {
            var earnedFrom = new DateTime(year, 1, 1);
            var earnedTo = new DateTime(year, 12, 31);
            var months = MonthsEarned(user, earnedFrom, earnedTo < asOf ? earnedTo : asOf);
            periods.Add(new HolidayPeriodDto
            {
                Account = HolidayAccounts.Week6,
                EarnedFrom = earnedFrom,
                EarnedTo = earnedTo,
                UsableFrom = new DateTime(year + 1, 5, 1),
                UsableTo = new DateTime(year + 2, 4, 30),
                EarnedHours = Math.Round(months * Week6HoursPerMonth * WeeklyHours(user) / FullTimeWeeklyHours, 2)
            });
        }

        return periods;
    }

    public static void SubtractUsedHours(User user, List<HolidayPeriodDto> periods, List<HolidayRequest> requests,
        List<DateTime> publicHolidays)
    {
        foreach (var request in requests.OrderBy(r => r.StartDate))
        {
            var hours = HoursForPeriod(user, request.StartDate, request.EndDate, publicHolidays);
            var usable = periods
                .Where(p => p.Account == request.Account
                            && p.UsableFrom <= request.StartDate
                            && p.UsableTo >= request.StartDate)
                .OrderBy(p => p.EarnedFrom)
                .ToList();

            foreach (var period in usable)
            {
                var take = Math.Min(hours, Math.Max(0, period.RemainingHours));
                period.UsedHours += take;
                hours -= take;
            }

            if (hours > 0 && usable.Count > 0)
                usable.Last().UsedHours += hours;
        }
    }

    public static double AvailableHours(List<HolidayPeriodDto> periods, string account, DateTime date)
    {
        return periods
            .Where(p => p.Account == account && p.UsableFrom <= date && p.UsableTo >= date)
            .Sum(p => Math.Max(0, p.RemainingHours));
    }

    public static bool IsMainHoliday(User user, DateTime start, DateTime end, List<DateTime> publicHolidays)
    {
        var inSummer = start.Month >= 5 && end.Month <= 9 && start.Year == end.Year;
        return inSummer && WorkingDays(user, start, end, publicHolidays) >= 15;
    }
}
