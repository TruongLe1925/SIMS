using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Repositories;

public interface IOrderRepository : IGenericRepository<Order>
{
    Task<Order?> GetOrderWithDetailsAsync(int orderId, CancellationToken cancellationToken = default);
}
