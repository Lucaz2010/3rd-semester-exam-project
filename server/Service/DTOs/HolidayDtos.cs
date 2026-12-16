using System.ComponentModel.DataAnnotations;
using Facet;
using Infrastructure.Entities;

namespace Service.DTOs;

public class CreateHolidayRequestDto
{
    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public string Account { get; set; } = "";

    [MaxLength(500)]
    public string? Comment { get; set; }
}

public class RejectHolidayRequestDto
{
    [Required, MinLength(3), MaxLength(500)]
    public string Reason { get; set; } = "";
}

public class CreatePayoutDto
{
    [Required]
    public Guid UserId { get; set; }

    [Required]
    public string Account { get; set; } = "";

    [Required]
    public DateTime PeriodEarnedFrom { get; set; }

    [Range(0.01, 1000)]
    public double Hours { get; set; }

    [Required]
    public string Reason { get; set; } = "";
}

[Facet(sourceType: typeof(Payout))]
public partial class PayoutDto;

public class EmployerCancelHolidayRequestDto
{
    [Required, MinLength(3), MaxLength(500)]
    public string Reason { get; set; } = "";
}

[Facet(sourceType: typeof(HolidayRequest), exclude: [nameof(HolidayRequest.User)])]
public partial class HolidayRequestDto
{
    public string Username { get; set; } = "";
    public double Hours { get; set; }
}

public class BalanceDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = "";
    public double Weeks1To5RemainingHours { get; set; }
    public double Week6RemainingHours { get; set; }
    public List<HolidayPeriodDto> Periods { get; set; } = [];
}
