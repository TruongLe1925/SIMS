namespace SIMS_V2.Application.DTOs.Order;

public class CheckoutResponseDto
{
    public bool Succeeded { get; set; }
    public string Message { get; set; } = string.Empty;
    public int? OrderId { get; set; }
    public decimal TotalAmount { get; set; }
}
