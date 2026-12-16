using System.ComponentModel.DataAnnotations;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Service.DTOs;

namespace Service;

public class RuleService(AppDbConnection db)
{
    public List<RuleParameterDto> GetParameters()
    {
        return db.RuleParameters
            .OrderBy(p => p.Key)
            .ThenByDescending(p => p.EffectiveFrom)
            .ToList()
            .Select(p => new RuleParameterDto(p))
            .ToList();
    }

    public RuleParameterDto AddParameter(CreateRuleParameterDto dto)
    {
        if (dto.Key != RuleKeys.Weeks1To5DaysPerMonth && dto.Key != RuleKeys.Week6HoursPerMonth
            && dto.Key != RuleKeys.NoticeMonthsOther && dto.Key != RuleKeys.NoticeMonthsMainHoliday)
            throw new ValidationException("Unknown rule.");

        if (dto.EffectiveFrom.Date < DateTime.Today)
            throw new ValidationException("A new value cannot start in the past, because that would change history.");

        if (db.RuleParameters.Any(p => p.Key == dto.Key && p.EffectiveFrom == dto.EffectiveFrom.Date))
            throw new ValidationException("This rule already has a value from that date.");

        var parameter = HolidayRules.Create(dto.Key, dto.Value, dto.EffectiveFrom);
        db.Insert(parameter);

        return new RuleParameterDto(parameter);
    }
}
