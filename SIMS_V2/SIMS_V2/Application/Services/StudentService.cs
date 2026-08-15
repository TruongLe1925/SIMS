using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Services;

public class StudentService : IStudentService
{
    private readonly IUnitOfWork _uow;

    public StudentService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task RegisterForCourseAsync(int studentId, int courseId, string semester, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.StudentCourses.GetByStudentCourseAsync(studentId, courseId, cancellationToken);
        if (existing is not null) throw new InvalidOperationException("Student already registered for this course");

        var studentCourse = new StudentCourse
        {
            StudentId = studentId,
            CourseId = courseId,
            Semester = semester,
            Status = "Registered"
        };

        await _uow.StudentCourses.AddAsync(studentCourse, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task EnrollInClassAsync(int studentId, int classId, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.Enrollments.GetByStudentClassAsync(studentId, classId, cancellationToken);
        if (existing is not null) throw new InvalidOperationException("Student already enrolled in class");

        var enrollments = await _uow.Enrollments.GetByClassIdAsync(classId, cancellationToken);
        var cls = await _uow.Classes.GetByIdAsync(classId, cancellationToken);
        if (cls is null) throw new KeyNotFoundException("Class not found");
        if (cls.MaxCapacity.HasValue && enrollments.Count >= cls.MaxCapacity.Value)
            throw new InvalidOperationException("Class is full");

        var enrollment = new Enrollment { StudentId = studentId, ClassId = classId };
        await _uow.Enrollments.AddAsync(enrollment, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Enrollment>> GetEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _uow.Enrollments.FindAsync(x => x.StudentId == studentId, cancellationToken);
    }

    public async Task<IReadOnlyList<StudentCourse>> GetStudentCoursesAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _uow.StudentCourses.GetByStudentIdAsync(studentId, cancellationToken);
    }

    public async Task<IReadOnlyList<CourseClass>> GetAvailableClassesAsync(int courseId, CancellationToken cancellationToken = default)
    {
        var allClasses = await _uow.Classes.FindAsync(x => x.CourseId == courseId, cancellationToken);
        var availableClasses = new List<CourseClass>();

        foreach (var c in allClasses)
        {
            var enrollments = await _uow.Enrollments.GetByClassIdAsync(c.ClassId, cancellationToken);
            if (!c.MaxCapacity.HasValue || enrollments.Count < c.MaxCapacity.Value)
            {
                availableClasses.Add(c);
            }
        }

        return availableClasses;
    }
}
