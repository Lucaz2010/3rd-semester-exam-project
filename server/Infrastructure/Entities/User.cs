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

    [Column, NotNull]
    public DateTime EmploymentStart { get; set; }

    [Column]
    public DateTime? EmploymentEnd { get; set; }

    [Column] public double MondayHours { get; set; } = 7.5;
    [Column] public double TuesdayHours { get; set; } = 7.5;
    [Column] public double WednesdayHours { get; set; } = 7.5;
    [Column] public double ThursdayHours { get; set; } = 7.5;
    [Column] public double FridayHours { get; set; } = 7;
}
