using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.DTOs.Payment;
using SIMS_V2.Application.Interfaces.Payments;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Application.Services;

public class PaymentService(
    IUnitOfWork unitOfWork,
    IPaymentStrategyFactory paymentStrategyFactory,
    SimsDbContext dbContext) : IPaymentService
{
    public async Task<PaymentResponseDto> ProcessPaymentAsync(PaymentRequestDto request, CancellationToken cancellationToken = default)
    {
        var order = await unitOfWork.Orders.GetOrderWithDetailsAsync(request.OrderId, cancellationToken);
        if (order is null)
        {
            return new PaymentResponseDto { Succeeded = false, Message = "Order not found." };
        }

        if (string.Equals(order.OrderStatus, "PAID", StringComparison.OrdinalIgnoreCase))
        {
            return new PaymentResponseDto { Succeeded = false, Message = "Order is already paid.", OrderStatus = order.OrderStatus };
        }

        var strategy = paymentStrategyFactory.Resolve(request.PaymentMethod);

        await using var tx = await dbContext.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var executionOk = await strategy.ExecuteAsync(order, cancellationToken);
            if (!executionOk)
            {
                await tx.RollbackAsync(cancellationToken);
                return new PaymentResponseDto { Succeeded = false, Message = "Payment execution failed." };
            }

            var payment = new Payment
            {
                OrderId = order.OrderId,
                PaymentDate = DateTime.UtcNow,
                PaymentMethod = strategy.Method,
                AmountPaid = order.TotalAmount,
                PaymentStatus = "COMPLETED"
            };

            await unitOfWork.Payments.AddAsync(payment, cancellationToken);

            order.OrderStatus = "PAID";
            unitOfWork.Orders.Update(order);

            var semester = $"{DateTime.UtcNow.Year}-S1";
            foreach (var detail in order.OrderDetails)
            {
                var existing = await unitOfWork.StudentCourses.FindAsync(
                    sc => sc.StudentId == order.StudentId && sc.CourseId == detail.CourseId,
                    cancellationToken);

                if (existing.Count == 0)
                {
                    await unitOfWork.StudentCourses.AddAsync(new StudentCourse
                    {
                        StudentId = order.StudentId,
                        CourseId = detail.CourseId,
                        Semester = semester,
                        Status = "ENROLLED"
                    }, cancellationToken);
                }
            }

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            return new PaymentResponseDto
            {
                Succeeded = true,
                Message = "Payment completed and enrollment created.",
                PaymentId = payment.PaymentId,
                OrderStatus = order.OrderStatus
            };
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }
}
