using SIMS_V2.Application.Interfaces.Payments;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Infrastructure.Payments;

public class BankPaymentStrategy : IPaymentStrategy
{
    public string Method => "Bank";

    public Task<bool> ExecuteAsync(Order order, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(order.TotalAmount > 0);
    }
}
