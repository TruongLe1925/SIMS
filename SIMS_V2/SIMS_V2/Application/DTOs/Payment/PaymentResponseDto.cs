namespace SIMS_V2.Application.DTOs.Payment;

public class PaymentResponseDto
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? PaymentId { get; set; }
    public string? OrderStatus { get; set; }
}
