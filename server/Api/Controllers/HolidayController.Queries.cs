using System.Security.Claims;
using Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.DTOs;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize]
public partial class HolidayController(HolidayService service) : ControllerBase
{
    private Guid CurrentUserId => Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    [HttpGet(nameof(GetMyRequests))]
    public List<HolidayRequestDto> GetMyRequests()
    {
        return service.GetMyRequests(CurrentUserId);
    }

    [HttpGet(nameof(GetMyBalance))]
    public BalanceDto GetMyBalance()
    {
        return service.GetBalance(CurrentUserId);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpGet(nameof(GetRequests))]
    public List<HolidayRequestDto> GetRequests([FromQuery] string? status)
    {
        return service.GetRequests(status);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpGet(nameof(GetPayouts))]
    public List<PayoutDto> GetPayouts()
    {
        return service.GetPayouts();
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpGet(nameof(GetAllBalances))]
    public List<BalanceDto> GetAllBalances()
    {
        return service.GetAllBalances();
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpGet(nameof(GetBalance) + "/{userId}")]
    public BalanceDto GetBalance([FromRoute] Guid userId)
    {
        return service.GetBalance(userId);
    }
}
