using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Services;

public interface IStudentService
{
    Task RegisterForCourseAsync(int studentId, int courseId, string semester, CancellationToken cancellationToken = default);
    Task EnrollInClassAsync(int studentId, int classId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Enrollment>> GetEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<StudentCourse>> GetStudentCoursesAsync(int studentId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CourseClass>> GetAvailableClassesAsync(int courseId, CancellationToken cancellationToken = default);
}
