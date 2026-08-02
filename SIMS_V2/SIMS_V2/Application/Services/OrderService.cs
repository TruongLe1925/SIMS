using SIMS_V2.Application.DTOs.Order;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Services;

public class OrderService(IUnitOfWork unitOfWork) : IOrderService
{
    public async Task<CheckoutResponseDto> CheckoutAsync(CheckoutRequestDto request, CancellationToken cancellationToken = default)
    {
        if (request.CourseIds.Count == 0)
        {
            return new CheckoutResponseDto { Succeeded = false, Message = "Cart is empty." };
        }

        var student = await unitOfWork.Students.GetByIdAsync(request.StudentId, cancellationToken);
        if (student is null)
        {
            return new CheckoutResponseDto { Succeeded = false, Message = "Student not found." };
        }

        var courseIds = request.CourseIds.Distinct().ToList();
        var courses = await unitOfWork.Courses.FindAsync(c => courseIds.Contains(c.CourseId), cancellationToken);
        if (courses.Count != courseIds.Count)
        {
            return new CheckoutResponseDto { Succeeded = false, Message = "One or more selected courses do not exist." };
        }

        var totalAmount = courses.Sum(c => c.Price);

        var order = new Order
        {
            StudentId = student.StudentId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = totalAmount,
            OrderStatus = "Pending"
        };

        await unitOfWork.Orders.AddAsync(order, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        foreach (var course in courses)
        {
            await unitOfWork.OrderDetails.AddAsync(new OrderDetail
            {
                OrderId = order.OrderId,
                CourseId = course.CourseId,
                UnitPrice = course.Price
            }, cancellationToken);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new CheckoutResponseDto
        {
            Succeeded = true,
            Message = "Checkout completed. Order is pending payment.",
            OrderId = order.OrderId,
            TotalAmount = totalAmount
        };
    }
}
