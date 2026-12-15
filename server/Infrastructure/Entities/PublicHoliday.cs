namespace Infrastructure.Entities;

using LinqToDB.Mapping;

[Table("public_holidays")]
public class PublicHoliday
{
    [PrimaryKey]
    public Guid PublicHolidayId { get; set; }

    [Column, NotNull]
    public DateTime Date { get; set; }

    [Column, NotNull]
    public string Name { get; set; } = "";
}
