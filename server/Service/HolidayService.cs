using System.ComponentModel.DataAnnotations;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Service.DTOs;

namespace Service;

public class HolidayService(AppDbConnection db)
{
    public HolidayRequestDto CreateRequest(Guid userId, CreateHolidayRequestDto dto)
    {
        var user = GetUser(userId);
        var publicHolidays = GetPublicHolidays();
        var start = dto.StartDate.Date;
        var end = dto.EndDate.Date;

        if (dto.Account != HolidayAccounts.Weeks1To5 && dto.Account != HolidayAccounts.Week6)
            throw new ValidationException("Invalid account.");
        if (end < start)
            throw new ValidationException("End date must be after start date.");
        if (start <= DateTime.Today)
            throw new ValidationException("Holiday must start in the future.");

        var hours = HolidayCalculator.HoursForPeriod(user, start, end, publicHolidays);
        if (hours == 0)
            throw new ValidationException("The period has no working days.");

        var rules = GetRules();
        var noticeKey = dto.Account == HolidayAccounts.Weeks1To5
                        && HolidayCalculator.IsMainHoliday(user, start, end, publicHolidays, rules)
            ? RuleKeys.NoticeMonthsMainHoliday
            : RuleKeys.NoticeMonthsOther;
        var noticeMonths = (int)rules.Get(noticeKey, DateTime.Today);
        if (start < DateTime.Today.AddMonths(noticeMonths))
            throw new ValidationException($"Holiday must be requested at least {noticeMonths} month(s) ahead.");

        var activeRequests = GetActiveRequests(userId);
        if (activeRequests.Any(r => r.StartDate <= end && r.EndDate >= start))
            throw new ValidationException("You already have holiday in this period.");

        var periods = HolidayCalculator.GetPeriods(user, start, rules);
        HolidayCalculator.SubtractPayouts(periods, GetPayouts(userId));
        HolidayCalculator.SubtractUsedHours(user, periods, activeRequests, publicHolidays);
        var available = HolidayCalculator.AvailableHours(periods, dto.Account, start);
        if (hours > available)
            throw new ValidationException($"Not enough holiday. Requested {hours} hours, available {available} hours.");

        var request = new HolidayRequest
        {
            HolidayRequestId = Guid.NewGuid(),
            UserId = userId,
            StartDate = start,
            EndDate = end,
            Account = dto.Account,
            Status = HolidayStatus.Pending,
            Comment = dto.Comment,
            CreatedAt = DateTime.Now
        };
        db.Insert(request);

        return ToDto(request, user, publicHolidays);
    }

    public List<HolidayRequestDto> GetMyRequests(Guid userId)
    {
        var user = GetUser(userId);
        var publicHolidays = GetPublicHolidays();

        return db.HolidayRequests
            .Where(r => r.UserId == userId)
            .OrderByDescending(r => r.StartDate)
            .ToList()
            .Select(r => ToDto(r, user, publicHolidays))
            .ToList();
    }

    public List<HolidayRequestDto> GetRequests(string? status)
    {
        var publicHolidays = GetPublicHolidays();

        var query = db.HolidayRequests.LoadWith(r => r.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(status))
            query = query.Where(r => r.Status == status);

        return query
            .OrderBy(r => r.StartDate)
            .ToList()
            .Select(r => ToDto(r, r.User, publicHolidays))
            .ToList();
    }

    public HolidayRequestDto ApproveRequest(Guid requestId, Guid decidedBy)
    {
        var request = GetRequest(requestId);
        if (request.Status != HolidayStatus.Pending)
            throw new ValidationException("Only pending requests can be approved.");

        request.Status = HolidayStatus.Approved;
        request.DecidedBy = decidedBy;
        db.Update(request);

        return ToDto(request, request.User, GetPublicHolidays());
    }

    public HolidayRequestDto RejectRequest(Guid requestId, Guid decidedBy, RejectHolidayRequestDto dto)
    {
        var request = GetRequest(requestId);
        if (request.Status != HolidayStatus.Pending)
            throw new ValidationException("Only pending requests can be rejected.");

        request.Status = HolidayStatus.Rejected;
        request.DecidedBy = decidedBy;
        request.DecisionReason = dto.Reason;
        db.Update(request);

        return ToDto(request, request.User, GetPublicHolidays());
    }

    public HolidayRequestDto CancelRequest(Guid requestId, Guid userId)
    {
        var request = GetRequest(requestId);
        if (request.UserId != userId)
            throw new UnauthorizedAccessException("You can only cancel your own requests.");
        if (request.Status != HolidayStatus.Pending && request.Status != HolidayStatus.Approved)
            throw new ValidationException("This request cannot be cancelled.");
        if (request.StartDate <= DateTime.Today)
            throw new ValidationException("A holiday that has started cannot be cancelled.");

        request.Status = HolidayStatus.Cancelled;
        db.Update(request);

        return ToDto(request, request.User, GetPublicHolidays());
    }

    public HolidayRequestDto EmployerCancelRequest(Guid requestId, Guid decidedBy, EmployerCancelHolidayRequestDto dto)
    {
        var request = GetRequest(requestId);
        if (request.Status != HolidayStatus.Approved)
            throw new ValidationException("Only approved holiday can be cancelled by the employer.");
        if (request.StartDate <= DateTime.Today)
            throw new ValidationException("A holiday that has started cannot be interrupted.");

        request.Status = HolidayStatus.Cancelled;
        request.DecidedBy = decidedBy;
        request.DecisionReason = dto.Reason;
        db.Update(request);

        return ToDto(request, request.User, GetPublicHolidays());
    }

    public PayoutDto RegisterPayout(Guid registeredBy, CreatePayoutDto dto)
    {
        var user = GetUser(dto.UserId);

        if (dto.Reason != PayoutReasons.Leaving && dto.Reason != PayoutReasons.FifthWeekNotTaken
            && dto.Reason != PayoutReasons.Week6NotUsed && dto.Reason != PayoutReasons.HolidayObstacle)
            throw new ValidationException("Invalid payout reason.");
        if (dto.Account != HolidayAccounts.Weeks1To5 && dto.Account != HolidayAccounts.Week6)
            throw new ValidationException("Invalid account.");

        // The 5th week: only from weeks 1-5 and at most one week of the person's own hours
        if (dto.Reason == PayoutReasons.FifthWeekNotTaken)
        {
            if (dto.Account != HolidayAccounts.Weeks1To5)
                throw new ValidationException("The 5th week can only be paid out from weeks 1-5.");

            var oneWeek = HolidayCalculator.WeeklyHours(user);
            if (dto.Hours > oneWeek)
                throw new ValidationException($"The 5th week is at most one week ({oneWeek} hours).");
        }

        if (dto.Reason == PayoutReasons.Week6NotUsed && dto.Account != HolidayAccounts.Week6)
            throw new ValidationException("This reason can only be used for the 6th week.");

        var balance = CalculateBalance(user, GetPublicHolidays());
        var period = balance.Periods.FirstOrDefault(p => p.Account == dto.Account
                                                         && p.EarnedFrom == dto.PeriodEarnedFrom.Date);
        if (period == null)
            throw new ValidationException("The period does not exist.");
        if (dto.Hours > period.RemainingHours)
            throw new ValidationException($"Only {period.RemainingHours} hours are left in this period.");

        var payout = new Payout
        {
            PayoutId = Guid.NewGuid(),
            UserId = user.UserId,
            Account = dto.Account,
            PeriodEarnedFrom = dto.PeriodEarnedFrom.Date,
            Hours = dto.Hours,
            Reason = dto.Reason,
            RegisteredBy = registeredBy,
            CreatedAt = DateTime.Now
        };
        db.Insert(payout);

        return new PayoutDto(payout);
    }

    public List<PayoutDto> GetPayouts()
    {
        return db.Payouts
            .OrderByDescending(p => p.CreatedAt)
            .ToList()
            .Select(p => new PayoutDto(p))
            .ToList();
    }

    public BalanceDto GetBalance(Guid userId)
    {
        return CalculateBalance(GetUser(userId), GetPublicHolidays());
    }

    public List<BalanceDto> GetAllBalances()
    {
        var publicHolidays = GetPublicHolidays();

        return db.Users
            .Where(u => u.Role != Roles.Admin)
            .OrderBy(u => u.Username)
            .ToList()
            .Select(u => CalculateBalance(u, publicHolidays))
            .ToList();
    }

    private BalanceDto CalculateBalance(User user, List<DateTime> publicHolidays)
    {
        var today = DateTime.Today;
        var periods = HolidayCalculator.GetPeriods(user, today, GetRules());
        HolidayCalculator.SubtractPayouts(periods, GetPayouts(user.UserId));
        HolidayCalculator.SubtractUsedHours(user, periods, GetActiveRequests(user.UserId), publicHolidays);

        return new BalanceDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Weeks1To5RemainingHours = HolidayCalculator.AvailableHours(periods, HolidayAccounts.Weeks1To5, today),
            Week6RemainingHours = HolidayCalculator.AvailableHours(periods, HolidayAccounts.Week6, today),
            Periods = periods
        };
    }

    private User GetUser(Guid userId)
    {
        return db.Users.FirstOrDefault(u => u.UserId == userId)
               ?? throw new KeyNotFoundException("User not found.");
    }

    private HolidayRequest GetRequest(Guid requestId)
    {
        return db.HolidayRequests.LoadWith(r => r.User).FirstOrDefault(r => r.HolidayRequestId == requestId)
               ?? throw new KeyNotFoundException("Holiday request not found.");
    }

    private List<HolidayRequest> GetActiveRequests(Guid userId)
    {
        return db.HolidayRequests
            .Where(r => r.UserId == userId
                        && (r.Status == HolidayStatus.Pending || r.Status == HolidayStatus.Approved))
            .ToList();
    }

    private List<Payout> GetPayouts(Guid userId)
    {
        return db.Payouts.Where(p => p.UserId == userId).ToList();
    }

    private HolidayRules GetRules()
    {
        return new HolidayRules(db.RuleParameters.ToList());
    }

    private List<DateTime> GetPublicHolidays()
    {
        return db.PublicHolidays.Select(p => p.Date).ToList();
    }

    private static HolidayRequestDto ToDto(HolidayRequest request, User user, List<DateTime> publicHolidays)
    {
        return new HolidayRequestDto(request)
        {
            Username = user.Username,
            Hours = HolidayCalculator.HoursForPeriod(user, request.StartDate, request.EndDate, publicHolidays)
        };
    }
}
