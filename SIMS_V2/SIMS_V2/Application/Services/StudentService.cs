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

    /// <summary>
    /// Registers a student for a specific course after validating duplicate enrollment.
    /// </summary>
    public async Task RegisterForCourseAsync(int studentId, int courseId, string semester, CancellationToken cancellationToken = default)
    {
        // Prevent duplicate course registration
        var existing = await _uow.StudentCourses.GetByStudentCourseAsync(studentId, courseId, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Student already registered for this course");

        var studentCourse = new StudentCourse
        {
            StudentId = studentId,
            CourseId = courseId,
            Semester = semester,
            Status = "Registered"
        };

        // Persist changes through Unit of Work
        await _uow.StudentCourses.AddAsync(studentCourse, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Enrolls a student into a specific class, ensuring capacity constraints and duplicate rules are met.
    /// </summary>
    public async Task EnrollInClassAsync(int studentId, int classId, CancellationToken cancellationToken = default)
    {
        // Guard clause: Validate existing enrollment in the target class
        var existing = await _uow.Enrollments.GetByStudentClassAsync(studentId, classId, cancellationToken);
        if (existing is not null)
            throw new InvalidOperationException("Student already enrolled in class");

        // Retrieve current class details and active enrollment count
        var enrollments = await _uow.Enrollments.GetByClassIdAsync(classId, cancellationToken);
        var cls = await _uow.Classes.GetByIdAsync(classId, cancellationToken);

        if (cls is null)
            throw new KeyNotFoundException("Class not found");

        // Validate class maximum capacity rule
        if (cls.MaxCapacity.HasValue && enrollments.Count >= cls.MaxCapacity.Value)
            throw new InvalidOperationException("Class is full");

        var enrollment = new Enrollment
        {
            StudentId = studentId,
            ClassId = classId
        };

        await _uow.Enrollments.AddAsync(enrollment, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Retrieves all active class enrollments for a specific student.
    /// </summary>
    public async Task<IReadOnlyList<Enrollment>> GetEnrollmentsAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _uow.Enrollments.FindAsync(x => x.StudentId == studentId, cancellationToken);
    }

    /// <summary>
    /// Retrieves all course records assigned to a specific student.
    /// </summary>
    public async Task<IReadOnlyList<StudentCourse>> GetStudentCoursesAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await _uow.StudentCourses.GetByStudentIdAsync(studentId, cancellationToken);
    }

    /// <summary>
    /// Filters and returns classes belonging to a course that still have available seats.
    /// </summary>
    public async Task<IReadOnlyList<CourseClass>> GetAvailableClassesAsync(int courseId, CancellationToken cancellationToken = default)
    {
        var allClasses = await _uow.Classes.FindAsync(x => x.CourseId == courseId, cancellationToken);
        var availableClasses = new List<CourseClass>();

        foreach (var c in allClasses)
        {
            // Check current seat availability against max capacity
            var enrollments = await _uow.Enrollments.GetByClassIdAsync(c.ClassId, cancellationToken);
            if (!c.MaxCapacity.HasValue || enrollments.Count < c.MaxCapacity.Value)
            {
                availableClasses.Add(c);
            }
        }

        return availableClasses;
    }
}
