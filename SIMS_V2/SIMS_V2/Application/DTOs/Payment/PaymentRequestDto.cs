using System.ComponentModel.DataAnnotations;

namespace SIMS_V2.Application.DTOs.Payment;

public class PaymentRequestDto
{
    [Range(1, int.MaxValue)]
    public int OrderId { get; set; }

    [Required]
    public string PaymentMethod { get; set; } = string.Empty;
}
