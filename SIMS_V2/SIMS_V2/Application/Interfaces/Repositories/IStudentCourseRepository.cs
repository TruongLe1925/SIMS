using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Repositories;

public interface IStudentCourseRepository : IGenericRepository<StudentCourse>
{
    Task<IReadOnlyList<StudentCourse>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<StudentCourse?> GetByStudentCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
}
