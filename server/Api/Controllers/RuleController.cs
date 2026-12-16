using Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.DTOs;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
public class RuleController(RuleService service) : ControllerBase
{
    [HttpGet(nameof(GetParameters))]
    public List<RuleParameterDto> GetParameters()
    {
        return service.GetParameters();
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost(nameof(AddParameter))]
    public RuleParameterDto AddParameter([FromBody] CreateRuleParameterDto dto)
    {
        return service.AddParameter(dto);
    }
}
