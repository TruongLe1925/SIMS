namespace SIMS_V2.Application.Interfaces.Payments;

public interface IPaymentStrategyFactory
{
    IPaymentStrategy Resolve(string paymentMethod);
}
