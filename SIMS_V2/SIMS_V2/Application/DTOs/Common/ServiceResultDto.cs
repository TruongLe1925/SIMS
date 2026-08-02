namespace SIMS_V2.Application.DTOs.Common;

public class ServiceResultDto
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
}
