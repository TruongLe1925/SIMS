using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Repositories;

public interface IUnitOfWork
{
    IUserRepository Users { get; }
    IStudentRepository Students { get; }
    ICourseRepository Courses { get; }
    IOrderRepository Orders { get; }
    IGenericRepository<Role> Roles { get; }
    IGenericRepository<AcademicProgram> AcademicPrograms { get; }
    IGenericRepository<StudentCourse> StudentCourses { get; }
    IGenericRepository<OrderDetail> OrderDetails { get; }
    IGenericRepository<Payment> Payments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
