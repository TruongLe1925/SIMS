using System.ComponentModel.DataAnnotations;

namespace SIMS_V2.Application.DTOs.Auth;

public class RegisterRequestDto
{
    [Required]
    [StringLength(50, MinimumLength = 3)]
    public string Username { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string FirstName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string LastName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }

    [StringLength(255)]
    public string? Address { get; set; }

    [Range(1, int.MaxValue)]
    public int ProgramId { get; set; }
}
