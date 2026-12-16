using System.ComponentModel.DataAnnotations;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Service;
using Service.DTOs;

namespace IntegrationTests;

public class RuleServiceTests : IDisposable
{
    private readonly AppDbConnection _db;
    private readonly RuleService _service;

    public RuleServiceTests()
    {
        var options = new DataOptions<AppDbConnection>(
            new DataOptions().UseSQLite("Data Source=:memory:"));
        _db = new AppDbConnection(options);
        _db.CreateTable<RuleParameter>();
        foreach (var parameter in HolidayRules.Defaults())
            _db.Insert(parameter);

        _service = new RuleService(_db);
    }

    public void Dispose() => _db.Dispose();

    [Fact]
    public void AddParameter_FutureDate_AddsNewRowAndKeepsOldOne()
    {
        _service.AddParameter(new CreateRuleParameterDto
        {
            Key = RuleKeys.Weeks1To5DaysPerMonth,
            Value = 2.16,
            EffectiveFrom = DateTime.Today.AddMonths(1)
        });

        var rows = _db.RuleParameters.Where(p => p.Key == RuleKeys.Weeks1To5DaysPerMonth).ToList();
        Assert.Equal(2, rows.Count);
        Assert.Contains(rows, p => p.Value == 2.08);
        Assert.Contains(rows, p => p.Value == 2.16);
    }

    [Fact]
    public void AddParameter_PastDate_Throws()
    {
        Assert.Throws<ValidationException>(() => _service.AddParameter(new CreateRuleParameterDto
        {
            Key = RuleKeys.Weeks1To5DaysPerMonth,
            Value = 2.16,
            EffectiveFrom = DateTime.Today.AddDays(-1)
        }));
    }

    [Fact]
    public void AddParameter_UnknownKey_Throws()
    {
        Assert.Throws<ValidationException>(() => _service.AddParameter(new CreateRuleParameterDto
        {
            Key = "SomethingElse",
            Value = 1,
            EffectiveFrom = DateTime.Today.AddMonths(1)
        }));
    }

    [Fact]
    public void GetParameters_ReturnsWholeHistory()
    {
        _service.AddParameter(new CreateRuleParameterDto
        {
            Key = RuleKeys.NoticeMonthsOther,
            Value = 2,
            EffectiveFrom = DateTime.Today.AddMonths(1)
        });

        Assert.Equal(HolidayRules.Defaults().Count + 1, _service.GetParameters().Count);
    }
}
