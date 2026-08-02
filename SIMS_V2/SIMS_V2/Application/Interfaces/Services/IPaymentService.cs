using SIMS_V2.Application.DTOs.Payment;

namespace SIMS_V2.Application.Interfaces.Services;

public interface IPaymentService
{
    Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default);
}
