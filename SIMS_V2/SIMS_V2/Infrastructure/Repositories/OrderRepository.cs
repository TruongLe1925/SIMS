using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class OrderRepository(SimsDbContext dbContext) : GenericRepository<Order>(dbContext), IOrderRepository
{
    public async Task<Order?> GetOrderWithDetailsAsync(int orderId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Orders
            .Include(o => o.OrderDetails)
                .ThenInclude(od => od.Course)
            .Include(o => o.Payments)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
    }
}
