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
    IStudentCourseRepository StudentCourses { get; }
    IGenericRepository<OrderDetail> OrderDetails { get; }
    IGenericRepository<Payment> Payments { get; }
    IInstructorRepository Instructors { get; }
    IClassRepository Classes { get; }
    IEnrollmentRepository Enrollments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
