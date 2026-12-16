using System.ComponentModel.DataAnnotations;
using Facet;
using Infrastructure.Entities;

namespace Service.DTOs;

[Facet(sourceType: typeof(RuleParameter))]
public partial class RuleParameterDto;

public class CreateRuleParameterDto
{
    [Required]
    public string Key { get; set; } = "";

    [Range(0, 100)]
    public double Value { get; set; }

    [Required]
    public DateTime EffectiveFrom { get; set; }
}
