using Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service.DTOs;

namespace Api.Controllers;

public partial class HolidayController
{
    [HttpPost(nameof(CreateRequest))]
    public HolidayRequestDto CreateRequest([FromBody] CreateHolidayRequestDto dto)
    {
        return service.CreateRequest(CurrentUserId, dto);
    }

    [HttpPost(nameof(CancelRequest) + "/{id}")]
    public HolidayRequestDto CancelRequest([FromRoute] Guid id)
    {
        return service.CancelRequest(id, CurrentUserId);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpPost(nameof(ApproveRequest) + "/{id}")]
    public HolidayRequestDto ApproveRequest([FromRoute] Guid id)
    {
        return service.ApproveRequest(id, CurrentUserId);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpPost(nameof(RejectRequest) + "/{id}")]
    public HolidayRequestDto RejectRequest([FromRoute] Guid id, [FromBody] RejectHolidayRequestDto dto)
    {
        return service.RejectRequest(id, CurrentUserId, dto);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpPost(nameof(RegisterPayout))]
    public PayoutDto RegisterPayout([FromBody] CreatePayoutDto dto)
    {
        return service.RegisterPayout(CurrentUserId, dto);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpPost(nameof(EmployerCancelRequest) + "/{id}")]
    public HolidayRequestDto EmployerCancelRequest([FromRoute] Guid id, [FromBody] EmployerCancelHolidayRequestDto dto)
    {
        return service.EmployerCancelRequest(id, CurrentUserId, dto);
    }
}
