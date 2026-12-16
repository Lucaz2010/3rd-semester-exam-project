using System.ComponentModel.DataAnnotations;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Service;
using Service.DTOs;

namespace IntegrationTests;

public class HolidayServiceTests : IDisposable
{
    private readonly AppDbConnection _db;
    private readonly HolidayService _service;
    private readonly User _employee;
    private readonly User _newEmployee;
    private readonly Guid _accountingId = Guid.NewGuid();

    public HolidayServiceTests()
    {
        var options = new DataOptions<AppDbConnection>(
            new DataOptions().UseSQLite("Data Source=:memory:"));
        _db = new AppDbConnection(options);

        _db.CreateTable<User>();
        _db.CreateTable<HolidayRequest>();
        _db.CreateTable<PublicHoliday>();
        _db.CreateTable<RuleParameter>();
        _db.CreateTable<Payout>();
        foreach (var parameter in HolidayRules.Defaults())
            _db.Insert(parameter);

        _employee = new User
        {
            UserId = Guid.NewGuid(),
            Username = "anna",
            PasswordHash = "hash",
            Role = Roles.Employee,
            EmploymentStart = new DateTime(2020, 1, 1)
        };
        _newEmployee = new User
        {
            UserId = Guid.NewGuid(),
            Username = "peter",
            PasswordHash = "hash",
            Role = Roles.Employee,
            EmploymentStart = DateTime.Today
        };
        _db.Insert(_employee);
        _db.Insert(_newEmployee);

        _service = new HolidayService(_db);
    }

    public void Dispose() => _db.Dispose();

    private static DateTime MondayInTwoMonths()
    {
        var day = DateTime.Today.AddMonths(2);
        while (day.DayOfWeek != DayOfWeek.Monday)
            day = day.AddDays(1);
        return day;
    }

    private static CreateHolidayRequestDto OneWeek(DateTime monday) => new()
    {
        StartDate = monday,
        EndDate = monday.AddDays(4),
        Account = HolidayAccounts.Weeks1To5
    };

    [Fact]
    public void CreateRequest_ValidWeek_IsPendingAndCosts37Hours()
    {
        var result = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));

        Assert.Equal(HolidayStatus.Pending, result.Status);
        Assert.Equal(37, result.Hours);
        Assert.Single(_db.HolidayRequests);
    }

    [Fact]
    public void CreateRequest_NotEnoughBalance_Throws()
    {
        var monday = MondayInTwoMonths();
        var dto = new CreateHolidayRequestDto
        {
            StartDate = monday,
            EndDate = monday.AddDays(11),
            Account = HolidayAccounts.Weeks1To5
        };

        Assert.Throws<ValidationException>(() => _service.CreateRequest(_newEmployee.UserId, dto));
    }

    [Fact]
    public void CreateRequest_LessThanOneMonthNotice_Throws()
    {
        var dto = new CreateHolidayRequestDto
        {
            StartDate = DateTime.Today.AddDays(7),
            EndDate = DateTime.Today.AddDays(13),
            Account = HolidayAccounts.Weeks1To5
        };

        Assert.Throws<ValidationException>(() => _service.CreateRequest(_employee.UserId, dto));
    }

    [Fact]
    public void CreateRequest_OverlappingRequest_Throws()
    {
        var monday = MondayInTwoMonths();
        _service.CreateRequest(_employee.UserId, OneWeek(monday));

        Assert.Throws<ValidationException>(() => _service.CreateRequest(_employee.UserId, OneWeek(monday.AddDays(2))));
    }

    [Fact]
    public void CreateRequest_InvalidAccount_Throws()
    {
        var dto = OneWeek(MondayInTwoMonths());
        dto.Account = "Week7";

        Assert.Throws<ValidationException>(() => _service.CreateRequest(_employee.UserId, dto));
    }

    [Fact]
    public void ApproveRequest_Pending_BecomesApprovedAndBalanceIsReduced()
    {
        var before = _service.GetBalance(_employee.UserId).Weeks1To5RemainingHours;
        var request = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));

        var result = _service.ApproveRequest(request.HolidayRequestId, _accountingId);

        Assert.Equal(HolidayStatus.Approved, result.Status);
        Assert.Equal(_accountingId, result.DecidedBy);
        Assert.True(_service.GetBalance(_employee.UserId).Weeks1To5RemainingHours <= before);
    }

    [Fact]
    public void RejectRequest_AlreadyApproved_Throws()
    {
        var request = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));
        _service.ApproveRequest(request.HolidayRequestId, _accountingId);

        Assert.Throws<ValidationException>(() => _service.RejectRequest(
            request.HolidayRequestId, _accountingId, new RejectHolidayRequestDto { Reason = "Busy period" }));
    }

    [Fact]
    public void RejectRequest_Pending_SavesReason()
    {
        var request = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));

        var result = _service.RejectRequest(
            request.HolidayRequestId, _accountingId, new RejectHolidayRequestDto { Reason = "Busy period" });

        Assert.Equal(HolidayStatus.Rejected, result.Status);
        Assert.Equal("Busy period", result.DecisionReason);
    }

    [Fact]
    public void CancelRequest_SomeoneElsesRequest_Throws()
    {
        var request = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.CancelRequest(request.HolidayRequestId, _newEmployee.UserId));
    }

    [Fact]
    public void CancelRequest_OwnRequest_FreesTheHoursAgain()
    {
        var monday = MondayInTwoMonths();
        var request = _service.CreateRequest(_employee.UserId, OneWeek(monday));

        _service.CancelRequest(request.HolidayRequestId, _employee.UserId);

        var again = _service.CreateRequest(_employee.UserId, OneWeek(monday));
        Assert.Equal(HolidayStatus.Pending, again.Status);
    }

    [Fact]
    public void EmployerCancelRequest_Approved_IsCancelledWithReason()
    {
        var request = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));
        _service.ApproveRequest(request.HolidayRequestId, _accountingId);

        var result = _service.EmployerCancelRequest(request.HolidayRequestId, _accountingId,
            new EmployerCancelHolidayRequestDto { Reason = "Important customer meeting" });

        Assert.Equal(HolidayStatus.Cancelled, result.Status);
        Assert.Equal("Important customer meeting", result.DecisionReason);
        Assert.Equal(_accountingId, result.DecidedBy);
    }

    [Fact]
    public void EmployerCancelRequest_Pending_Throws()
    {
        var request = _service.CreateRequest(_employee.UserId, OneWeek(MondayInTwoMonths()));

        Assert.Throws<ValidationException>(() => _service.EmployerCancelRequest(request.HolidayRequestId,
            _accountingId, new EmployerCancelHolidayRequestDto { Reason = "Busy period" }));
    }

    [Fact]
    public void EmployerCancelRequest_HolidayAlreadyStarted_Throws()
    {
        var started = new HolidayRequest
        {
            HolidayRequestId = Guid.NewGuid(),
            UserId = _employee.UserId,
            StartDate = DateTime.Today.AddDays(-1),
            EndDate = DateTime.Today.AddDays(3),
            Account = HolidayAccounts.Weeks1To5,
            Status = HolidayStatus.Approved,
            CreatedAt = DateTime.Now
        };
        _db.Insert(started);

        Assert.Throws<ValidationException>(() => _service.EmployerCancelRequest(started.HolidayRequestId,
            _accountingId, new EmployerCancelHolidayRequestDto { Reason = "Busy period" }));
    }

    private HolidayPeriodDto PeriodWithHoursLeft()
    {
        return _service.GetBalance(_employee.UserId).Periods
            .First(p => p.Account == HolidayAccounts.Weeks1To5 && p.RemainingHours > 37);
    }

    private CreatePayoutDto Payout(HolidayPeriodDto period, double hours, string reason) => new()
    {
        UserId = _employee.UserId,
        Account = period.Account,
        PeriodEarnedFrom = period.EarnedFrom,
        Hours = hours,
        Reason = reason
    };

    [Fact]
    public void RegisterPayout_ReducesRemainingHoursOfThatPeriod()
    {
        var period = PeriodWithHoursLeft();

        _service.RegisterPayout(_accountingId, Payout(period, 37, PayoutReasons.FifthWeekNotTaken));

        var after = _service.GetBalance(_employee.UserId).Periods
            .Single(p => p.Account == period.Account && p.EarnedFrom == period.EarnedFrom);
        Assert.Equal(37, after.PaidOutHours);
        Assert.Equal(Math.Round(period.RemainingHours - 37, 2), after.RemainingHours);
    }

    [Fact]
    public void RegisterPayout_MoreThanRemaining_Throws()
    {
        var period = PeriodWithHoursLeft();

        Assert.Throws<ValidationException>(() => _service.RegisterPayout(_accountingId,
            Payout(period, period.RemainingHours + 1, PayoutReasons.Leaving)));
    }

    [Fact]
    public void RegisterPayout_FifthWeekMoreThanOneWeek_Throws()
    {
        var period = PeriodWithHoursLeft();

        Assert.Throws<ValidationException>(() => _service.RegisterPayout(_accountingId,
            Payout(period, 38, PayoutReasons.FifthWeekNotTaken)));
    }

    [Fact]
    public void RegisterPayout_Week6ReasonOnWeeks1To5_Throws()
    {
        var period = PeriodWithHoursLeft();

        Assert.Throws<ValidationException>(() => _service.RegisterPayout(_accountingId,
            Payout(period, 7.5, PayoutReasons.Week6NotUsed)));
    }

    [Fact]
    public void RegisterPayout_InvalidReason_Throws()
    {
        var period = PeriodWithHoursLeft();

        Assert.Throws<ValidationException>(() => _service.RegisterPayout(_accountingId,
            Payout(period, 7.5, "Employee asked for it")));
    }

    [Fact]
    public void GetAllBalances_ReturnsEveryEmployee()
    {
        var balances = _service.GetAllBalances();

        Assert.Equal(2, balances.Count);
    }
}
