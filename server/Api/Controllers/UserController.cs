using Infrastructure.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Service;
using Service.DTOs;

namespace Api.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController(UserService service) : ControllerBase
{
    [HttpPost(nameof(Login))]
    public LoginResponseDto Login([FromBody] LoginRequestDto dto)
    {
        return service.Login(dto);
    }

    [Authorize(Roles = Roles.Admin)]
    [HttpPost(nameof(CreateUser))]
    public UserDto CreateUser([FromBody] CreateUserRequestDto dto)
    {
        return service.CreateUser(dto);
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpGet(nameof(GetUsers))]
    public List<UserDto> GetUsers()
    {
        return service.GetUsers();
    }

    [Authorize(Roles = $"{Roles.Admin},{Roles.Accounting}")]
    [HttpPost(nameof(SetEmploymentEnd) + "/{userId}")]
    public UserDto SetEmploymentEnd([FromRoute] Guid userId, [FromQuery] DateTime employmentEnd)
    {
        return service.SetEmploymentEnd(userId, employmentEnd);
    }
}
