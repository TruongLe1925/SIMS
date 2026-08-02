using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Payments;

public interface IPaymentStrategy
{
    string Method { get; }
    Task<bool> ExecuteAsync(Order order, CancellationToken cancellationToken = default);
}
