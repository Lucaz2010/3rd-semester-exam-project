namespace Infrastructure.Entities;

using LinqToDB.Mapping;

[Table("holiday_requests")]
public class HolidayRequest
{
    [PrimaryKey]
    public Guid HolidayRequestId { get; set; }

    [Column, NotNull]
    public Guid UserId { get; set; }

    [Column, NotNull]
    public DateTime StartDate { get; set; }

    [Column, NotNull]
    public DateTime EndDate { get; set; }

    [Column, NotNull]
    public string Account { get; set; } = HolidayAccounts.Weeks1To5;

    [Column, NotNull]
    public string Status { get; set; } = HolidayStatus.Pending;

    [Column]
    public string? Comment { get; set; }

    [Column]
    public Guid? DecidedBy { get; set; }

    [Column]
    public string? DecisionReason { get; set; }

    [Column, NotNull]
    public DateTime CreatedAt { get; set; }

    [Association(ThisKey = nameof(UserId), OtherKey = nameof(Entities.User.UserId))]
    public User User { get; set; } = null!;
}
