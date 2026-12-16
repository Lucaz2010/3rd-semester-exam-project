using System.ComponentModel.DataAnnotations;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Service.DTOs;
using Service.Security;

namespace Service;

public class UserService(AppDbConnection db, IPasswordHasher passwordHasher, ITokenService tokenService)
{
    public List<UserDto> GetUsers()
    {
        return db.Users
            .OrderBy(u => u.Username)
            .ToList()
            .Select(u => new UserDto(u))
            .ToList();
    }

    public UserDto CreateUser(CreateUserRequestDto dto)
    {
        if (dto.Role != Roles.Employee && dto.Role != Roles.Accounting && dto.Role != Roles.Admin)
            throw new ValidationException("Invalid role.");

        if (db.Users.Any(u => u.Username == dto.Username))
            throw new ValidationException("Username is already taken.");

        var user = new User
        {
            UserId = Guid.NewGuid(),
            Username = dto.Username,
            PasswordHash = passwordHasher.HashAndSaltPassword(dto.Password),
            Role = dto.Role,
            EmploymentStart = dto.EmploymentStart.Date,
            MondayHours = dto.MondayHours,
            TuesdayHours = dto.TuesdayHours,
            WednesdayHours = dto.WednesdayHours,
            ThursdayHours = dto.ThursdayHours,
            FridayHours = dto.FridayHours
        };
        db.Insert(user);

        return new UserDto(user);
    }

    public UserDto SetEmploymentEnd(Guid userId, DateTime employmentEnd)
    {
        var user = db.Users.FirstOrDefault(u => u.UserId == userId)
                   ?? throw new KeyNotFoundException("User not found.");

        if (employmentEnd.Date < user.EmploymentStart)
            throw new ValidationException("Employment cannot end before it started.");

        user.EmploymentEnd = employmentEnd.Date;
        db.Update(user);

        return new UserDto(user);
    }

    public LoginResponseDto Login(LoginRequestDto dto)
    {
        var user = db.Users.FirstOrDefault(u => u.Username == dto.Username);

        if (user == null || !passwordHasher.VerifyPassword(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid username or password.");

        return new LoginResponseDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Role = user.Role,
            Token = tokenService.GenerateToken(user)
        };
    }
}