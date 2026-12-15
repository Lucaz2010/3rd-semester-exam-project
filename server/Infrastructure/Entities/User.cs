namespace Infrastructure.Entities;

using LinqToDB.Mapping;

[Table("users")]
public class User
{
    [PrimaryKey]
    public Guid UserId { get; set; }

    [Column, NotNull]
    public string Username { get; set; } = "";

    [Column, NotNull]
    public string PasswordHash { get; set; } = "";

    [Column, NotNull]
    public string Role { get; set; } = Roles.Employee;
}
