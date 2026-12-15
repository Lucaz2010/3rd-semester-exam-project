using System.ComponentModel.DataAnnotations;

namespace Service.DTOs;

public record CreateUserRequestDto
{
    [Required, MinLength(3), MaxLength(50)]
    public string Username { get; set; } = "";

    [Required, MinLength(8), MaxLength(128)]
    public string Password { get; set; } = "";

    [Required]
    public string Role { get; set; } = "";

    [Required]
    public DateTime EmploymentStart { get; set; }

    [Range(0, 24)] public double MondayHours { get; set; } = 7.5;
    [Range(0, 24)] public double TuesdayHours { get; set; } = 7.5;
    [Range(0, 24)] public double WednesdayHours { get; set; } = 7.5;
    [Range(0, 24)] public double ThursdayHours { get; set; } = 7.5;
    [Range(0, 24)] public double FridayHours { get; set; } = 7;
}
