using SIMS_V2.Application.DTOs.Order;

namespace SIMS_V2.Application.Interfaces.Services;

public interface IOrderService
{
    Task<CheckoutResponseDto> CheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken = default);
}
