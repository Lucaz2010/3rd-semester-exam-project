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
}
