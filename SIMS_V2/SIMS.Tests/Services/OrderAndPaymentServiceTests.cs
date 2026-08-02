using FluentAssertions;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Moq;
using SIMS_V2.Application.DTOs.Order;
using SIMS_V2.Application.DTOs.Payment;
using SIMS_V2.Application.Interfaces.Payments;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Services;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;
using SIMS_V2.Infrastructure.Repositories;

namespace SIMS.Tests.Services;

public class OrderAndPaymentServiceTests
{
    [Fact]
    public async Task CheckoutAsync_ShouldCalculateTotal_AndCreatePendingOrder()
    {
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var studentRepoMock = new Mock<IStudentRepository>();
        var courseRepoMock = new Mock<ICourseRepository>();
        var orderRepoMock = new Mock<IOrderRepository>();
        var orderDetailRepoMock = new Mock<IGenericRepository<OrderDetail>>();

        unitOfWorkMock.SetupGet(x => x.Students).Returns(studentRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.Courses).Returns(courseRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.Orders).Returns(orderRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.OrderDetails).Returns(orderDetailRepoMock.Object);

        studentRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Student { StudentId = 1, ProgramId = 1 });

        courseRepoMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Course, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Course>
            {
                new() { CourseId = 10, Price = 120m },
                new() { CourseId = 11, Price = 180m }
            });

        Order? savedOrder = null;
        var savedDetails = new List<OrderDetail>();

        orderRepoMock.Setup(x => x.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Callback<Order, CancellationToken>((o, _) =>
            {
                o.OrderId = 55;
                savedOrder = o;
            })
            .Returns(Task.CompletedTask);

        orderDetailRepoMock.Setup(x => x.AddAsync(It.IsAny<OrderDetail>(), It.IsAny<CancellationToken>()))
            .Callback<OrderDetail, CancellationToken>((d, _) => savedDetails.Add(d))
            .Returns(Task.CompletedTask);

        unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var service = new OrderService(unitOfWorkMock.Object);

        var result = await service.CheckoutAsync(new CheckoutRequestDto
        {
            StudentId = 1,
            CourseIds = new List<int> { 10, 11 }
        });

        result.Succeeded.Should().BeTrue();
        result.TotalAmount.Should().Be(300m);
        result.OrderId.Should().Be(55);
        savedOrder.Should().NotBeNull();
        savedOrder!.OrderStatus.Should().Be("Pending");
        savedDetails.Should().HaveCount(2);
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldUpdateOrderAndEnroll_WhenStrategySucceeds()
    {
        await using var context = await CreateSqliteContextAsync();

        var orderId = await SeedPendingOrderAsync(context);
        var unitOfWork = new UnitOfWork(context);
        var strategyFactory = new FakePaymentStrategyFactory(new FakePaymentStrategy("Bank", true));
        var service = new PaymentService(unitOfWork, strategyFactory, context);

        var result = await service.ProcessPaymentAsync(new PaymentRequestDto
        {
            OrderId = orderId,
            PaymentMethod = "Bank"
        });

        result.Succeeded.Should().BeTrue();

        var order = await context.Orders.Include(x => x.OrderDetails).FirstAsync(x => x.OrderId == orderId);
        order.OrderStatus.Should().Be("PAID");

        var payments = await context.Payments.Where(x => x.OrderId == orderId).ToListAsync();
        payments.Should().HaveCount(1);
        payments[0].PaymentStatus.Should().Be("COMPLETED");

        var enrollments = await context.StudentCourses.Where(x => x.StudentId == order.StudentId).ToListAsync();
        enrollments.Should().HaveCount(order.OrderDetails.Count);
        enrollments.Should().OnlyContain(x => x.Status == "ENROLLED");
    }

    [Fact]
    public async Task ProcessPaymentAsync_ShouldRollback_WhenStrategyFails()
    {
        await using var context = await CreateSqliteContextAsync();

        var orderId = await SeedPendingOrderAsync(context);
        var unitOfWork = new UnitOfWork(context);
        var strategyFactory = new FakePaymentStrategyFactory(new FakePaymentStrategy("Card", false));
        var service = new PaymentService(unitOfWork, strategyFactory, context);

        var result = await service.ProcessPaymentAsync(new PaymentRequestDto
        {
            OrderId = orderId,
            PaymentMethod = "Card"
        });

        result.Succeeded.Should().BeFalse();
        result.Message.Should().Be("Payment execution failed.");

        var order = await context.Orders.FirstAsync(x => x.OrderId == orderId);
        order.OrderStatus.Should().Be("Pending");

        (await context.Payments.CountAsync(x => x.OrderId == orderId)).Should().Be(0);
        (await context.StudentCourses.CountAsync(x => x.StudentId == order.StudentId)).Should().Be(0);
    }

    private static async Task<SimsDbContext> CreateSqliteContextAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();

        var options = new DbContextOptionsBuilder<SimsDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new SimsDbContext(options);
        await context.Database.EnsureCreatedAsync();
        return context;
    }

    private static async Task<int> SeedPendingOrderAsync(SimsDbContext context)
    {
        var program = new AcademicProgram { ProgramName = "HND Computing", Description = "Test" };
        await context.AcademicPrograms.AddAsync(program);
        await context.SaveChangesAsync();

        var student = new Student { FirstName = "Test", LastName = "Student", ProgramId = program.ProgramId };
        await context.Students.AddAsync(student);

        var course1 = new Course { CourseName = "C#", Credits = 15, Price = 100m, ProgramId = program.ProgramId };
        var course2 = new Course { CourseName = "SQL", Credits = 15, Price = 200m, ProgramId = program.ProgramId };
        await context.Courses.AddRangeAsync(course1, course2);
        await context.SaveChangesAsync();

        var order = new Order
        {
            StudentId = student.StudentId,
            OrderDate = DateTime.UtcNow,
            TotalAmount = 300m,
            OrderStatus = "Pending"
        };

        await context.Orders.AddAsync(order);
        await context.SaveChangesAsync();

        await context.OrderDetails.AddRangeAsync(
            new OrderDetail { OrderId = order.OrderId, CourseId = course1.CourseId, UnitPrice = 100m },
            new OrderDetail { OrderId = order.OrderId, CourseId = course2.CourseId, UnitPrice = 200m });

        await context.SaveChangesAsync();
        return order.OrderId;
    }

    private sealed class FakePaymentStrategyFactory(IPaymentStrategy strategy) : IPaymentStrategyFactory
    {
        public IPaymentStrategy Resolve(string paymentMethod)
        {
            return strategy;
        }
    }

    private sealed class FakePaymentStrategy(string method, bool shouldSucceed) : IPaymentStrategy
    {
        public string Method => method;

        public Task<bool> ExecuteAsync(Order order, CancellationToken cancellationToken = default)
        {
            return Task.FromResult(shouldSucceed);
        }
    }
}
