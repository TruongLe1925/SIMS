using SIMS_V2.Application.Interfaces.Payments;

namespace SIMS_V2.Infrastructure.Payments;

public class PaymentStrategyFactory(IEnumerable<IPaymentStrategy> strategies) : IPaymentStrategyFactory
{
    private readonly Dictionary<string, IPaymentStrategy> _strategies = strategies
        .ToDictionary(s => s.Method, StringComparer.OrdinalIgnoreCase);

    public IPaymentStrategy Resolve(string paymentMethod)
    {
        if (_strategies.TryGetValue(paymentMethod, out var strategy))
        {
            return strategy;
        }

        throw new NotSupportedException($"Unsupported payment method: {paymentMethod}");
    }
}
