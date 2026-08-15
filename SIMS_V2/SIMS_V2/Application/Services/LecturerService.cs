using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Services;

public class LecturerService : ILecturerService
{
    private readonly IUnitOfWork _uow;

    public LecturerService(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<IReadOnlyList<Student>> GetAllStudentsAsync(CancellationToken cancellationToken = default)
    {
        return await _uow.Students.GetAllAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Student>> GetStudentsByInstructorIdAsync(int instructorId, CancellationToken cancellationToken = default)
    {
        var classes = await _uow.Classes.GetByInstructorIdAsync(instructorId, cancellationToken);
        var studentList = new List<Student>();

        foreach (var c in classes)
        {
            var enrollments = await _uow.Enrollments.GetByClassIdAsync(c.ClassId, cancellationToken);
            foreach (var e in enrollments)
            {
                var student = await _uow.Students.GetByIdAsync(e.StudentId, cancellationToken);
                if (student is not null && !studentList.Any(s => s.StudentId == student.StudentId))
                    studentList.Add(student);
            }
        }

        return studentList;
    }

    public async Task<IReadOnlyList<CourseClass>> GetClassesByInstructorIdAsync(int instructorId, CancellationToken cancellationToken = default)
    {
        return await _uow.Classes.GetByInstructorIdAsync(instructorId, cancellationToken);
    }

    public async Task<CourseClass> CreateClassAsync(CourseClass courseClass, CancellationToken cancellationToken = default)
    {
        await _uow.Classes.AddAsync(courseClass, cancellationToken);
        await _uow.SaveChangesAsync(cancellationToken);
        return courseClass;
    }

    public async Task UpdateClassAsync(int classId, CourseClass courseClass, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.Classes.GetByIdAsync(classId, cancellationToken);
        if (existing is null) throw new KeyNotFoundException("Class not found");

        existing.ClassCode = courseClass.ClassCode;
        existing.CourseId = courseClass.CourseId;
        existing.InstructorId = courseClass.InstructorId;
        existing.Semester = courseClass.Semester;
        existing.MaxCapacity = courseClass.MaxCapacity;

        _uow.Classes.Update(existing);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteClassAsync(int classId, CancellationToken cancellationToken = default)
    {
        var existing = await _uow.Classes.GetByIdAsync(classId, cancellationToken);
        if (existing is null) throw new KeyNotFoundException("Class not found");

        _uow.Classes.Remove(existing);
        await _uow.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Enrollment>> GetEnrollmentsByClassIdAsync(int classId, CancellationToken cancellationToken = default)
    {
        return await _uow.Enrollments.GetByClassIdAsync(classId, cancellationToken);
    }

    public async Task GradeStudentAsync(int enrollmentId, double grade, CancellationToken cancellationToken = default)
    {
        var enrollment = await _uow.Enrollments.GetByIdAsync(enrollmentId, cancellationToken);
        if (enrollment is null) throw new KeyNotFoundException("Enrollment not found");

        enrollment.Grade = grade;
        enrollment.Status = grade >= 5.0 ? "Passed" : "Failed";
        _uow.Enrollments.Update(enrollment);

        // Also update the corresponding StudentCourse record
        var cls = await _uow.Classes.GetByIdAsync(enrollment.ClassId, cancellationToken);
        if (cls is not null)
        {
            var studentCourse = await _uow.StudentCourses.GetByStudentCourseAsync(enrollment.StudentId, cls.CourseId, cancellationToken);
            if (studentCourse is not null)
            {
                studentCourse.Grade = grade;
                studentCourse.Status = grade >= 5.0 ? "Passed" : "Failed";
                _uow.StudentCourses.Update(studentCourse);
            }
        }

        await _uow.SaveChangesAsync(cancellationToken);
    }
}
