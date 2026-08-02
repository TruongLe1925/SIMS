namespace SIMS_V2.Application.DTOs.Auth;

public class AuthResponseDto
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? UserId { get; set; }
    public string? Username { get; set; }
    public string? RoleName { get; set; }
}
