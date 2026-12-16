using System.ComponentModel.DataAnnotations;
using Infrastructure.Data;
using Infrastructure.Entities;
using LinqToDB;
using Microsoft.Extensions.Configuration;
using Service;
using Service.DTOs;
using Service.Security;

namespace IntegrationTests;

public class UserServiceTests : IDisposable
{
    private readonly AppDbConnection _db;
    private readonly UserService _service;

    public UserServiceTests()
    {
        var options = new DataOptions<AppDbConnection>(
            new DataOptions().UseSQLite("Data Source=:memory:"));
        _db = new AppDbConnection(options);
        _db.CreateTable<User>();

        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test",
                ["JwtSecret"] = "a-test-secret-that-is-long-enough-for-hmac-sha256"
            })
            .Build();

        _service = new UserService(_db, new Argon2PasswordHasher(), new JwtTokenService(configuration));
    }

    public void Dispose() => _db.Dispose();

    private static CreateUserRequestDto Anna() => new()
    {
        Username = "anna",
        Password = "Employee1!",
        Role = Roles.Employee,
        EmploymentStart = new DateTime(2024, 1, 1)
    };

    [Fact]
    public void CreateUser_StoresHashedPassword()
    {
        _service.CreateUser(Anna());

        var user = _db.Users.Single();
        Assert.NotEqual("Employee1!", user.PasswordHash);
    }

    [Fact]
    public void CreateUser_InvalidRole_Throws()
    {
        var dto = Anna();
        dto.Role = "SuperAdmin";

        Assert.Throws<ValidationException>(() => _service.CreateUser(dto));
    }

    [Fact]
    public void CreateUser_DuplicateUsername_Throws()
    {
        _service.CreateUser(Anna());

        Assert.Throws<ValidationException>(() => _service.CreateUser(Anna()));
    }

    [Fact]
    public void Login_CorrectPassword_ReturnsToken()
    {
        _service.CreateUser(Anna());

        var result = _service.Login(new LoginRequestDto { Username = "anna", Password = "Employee1!" });

        Assert.False(string.IsNullOrEmpty(result.Token));
        Assert.Equal(Roles.Employee, result.Role);
    }

    [Fact]
    public void SetEmploymentEnd_ValidDate_IsSaved()
    {
        var user = _service.CreateUser(Anna());

        _service.SetEmploymentEnd(user.UserId, new DateTime(2026, 12, 31));

        Assert.Equal(new DateTime(2026, 12, 31), _db.Users.Single().EmploymentEnd);
    }

    [Fact]
    public void SetEmploymentEnd_BeforeStart_Throws()
    {
        var user = _service.CreateUser(Anna());

        Assert.Throws<ValidationException>(() => _service.SetEmploymentEnd(user.UserId, new DateTime(2023, 12, 31)));
    }

    [Fact]
    public void Login_WrongPassword_Throws()
    {
        _service.CreateUser(Anna());

        Assert.Throws<UnauthorizedAccessException>(() =>
            _service.Login(new LoginRequestDto { Username = "anna", Password = "wrong-password" }));
    }
}
