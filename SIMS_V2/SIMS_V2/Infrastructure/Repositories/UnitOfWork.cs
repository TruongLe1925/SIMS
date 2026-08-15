using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class UnitOfWork(SimsDbContext dbContext) : IUnitOfWork
{
    private readonly SimsDbContext _dbContext = dbContext;

    public IUserRepository Users { get; } = new UserRepository(dbContext);
    public IStudentRepository Students { get; } = new StudentRepository(dbContext);
    public ICourseRepository Courses { get; } = new CourseRepository(dbContext);
    public IOrderRepository Orders { get; } = new OrderRepository(dbContext);
    public IGenericRepository<Role> Roles { get; } = new GenericRepository<Role>(dbContext);
    public IGenericRepository<AcademicProgram> AcademicPrograms { get; } = new GenericRepository<AcademicProgram>(dbContext);
    public IStudentCourseRepository StudentCourses { get; } = new StudentCourseRepository(dbContext);
    public IGenericRepository<OrderDetail> OrderDetails { get; } = new GenericRepository<OrderDetail>(dbContext);
    public IGenericRepository<Payment> Payments { get; } = new GenericRepository<Payment>(dbContext);
    public IInstructorRepository Instructors { get; } = new InstructorRepository(dbContext);
    public IClassRepository Classes { get; } = new ClassRepository(dbContext);
    public IEnrollmentRepository Enrollments { get; } = new EnrollmentRepository(dbContext);

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return _dbContext.SaveChangesAsync(cancellationToken);
    }
}
