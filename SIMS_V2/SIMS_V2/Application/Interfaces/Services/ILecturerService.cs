using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Services;

public interface ILecturerService
{
    Task<IReadOnlyList<Student>> GetAllStudentsAsync(CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Student>> GetStudentsByInstructorIdAsync(int instructorId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CourseClass>> GetClassesByInstructorIdAsync(int instructorId, CancellationToken cancellationToken = default);
    Task<CourseClass> CreateClassAsync(CourseClass courseClass, CancellationToken cancellationToken = default);
    Task UpdateClassAsync(int classId, CourseClass courseClass, CancellationToken cancellationToken = default);
    Task DeleteClassAsync(int classId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Enrollment>> GetEnrollmentsByClassIdAsync(int classId, CancellationToken cancellationToken = default);
    Task GradeStudentAsync(int enrollmentId, double grade, CancellationToken cancellationToken = default);
}
