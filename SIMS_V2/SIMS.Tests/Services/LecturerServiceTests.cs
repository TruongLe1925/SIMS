using FluentAssertions;
using Moq;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS.Tests.Services;

public class LecturerServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IClassRepository> _classRepoMock = new();
    private readonly Mock<IEnrollmentRepository> _enrollmentRepoMock = new();
    private readonly Mock<IStudentRepository> _studentRepoMock = new();

    private readonly LecturerService _service;

    public LecturerServiceTests()
    {
        _uowMock.SetupGet(x => x.Classes).Returns(_classRepoMock.Object);
        _uowMock.SetupGet(x => x.Enrollments).Returns(_enrollmentRepoMock.Object);
        _uowMock.SetupGet(x => x.Students).Returns(_studentRepoMock.Object);

        _service = new LecturerService(_uowMock.Object);
    }

    [Fact]
    public async Task GetAllStudentsAsync_ReturnsAllStudents()
    {
        var students = new List<Student>
        {
            new() { StudentId = 1, FirstName = "John", LastName = "Doe" },
            new() { StudentId = 2, FirstName = "Jane", LastName = "Smith" }
        };
        _studentRepoMock.Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(students);

        var result = await _service.GetAllStudentsAsync();

        result.Should().HaveCount(2);
        result.First().StudentId.Should().Be(1);
    }

    [Fact]
    public async Task GetStudentsByInstructorIdAsync_ReturnsStudents()
    {
        var cls = new CourseClass { ClassId = 1, InstructorId = 2 };
        _classRepoMock.Setup(x => x.GetByInstructorIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { cls });

        var enrollment = new Enrollment { EnrollmentId = 5, StudentId = 10, ClassId = 1 };
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(new[] { enrollment });

        var student = new Student { StudentId = 10, FirstName = "A", LastName = "B" };
        _studentRepoMock.Setup(x => x.GetByIdAsync(10, It.IsAny<CancellationToken>())).ReturnsAsync(student);

        var result = await _service.GetStudentsByInstructorIdAsync(2);

        result.Should().HaveCount(1);
        result.First().StudentId.Should().Be(10);
    }

    [Fact]
    public async Task GetClassesByInstructorIdAsync_ReturnsClasses()
    {
        var classes = new List<CourseClass>
        {
            new() { ClassId = 1, InstructorId = 2, ClassCode = "CS101" },
            new() { ClassId = 2, InstructorId = 2, ClassCode = "CS102" }
        };
        _classRepoMock.Setup(x => x.GetByInstructorIdAsync(2, It.IsAny<CancellationToken>())).ReturnsAsync(classes);

        var result = await _service.GetClassesByInstructorIdAsync(2);

        result.Should().HaveCount(2);
        result.First().ClassCode.Should().Be("CS101");
    }

    [Fact]
    public async Task CreateClassAsync_AddsClass()
    {
        var courseClass = new CourseClass { ClassId = 1, ClassCode = "CS101", InstructorId = 2 };
        _classRepoMock.Setup(x => x.AddAsync(courseClass, It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _service.CreateClassAsync(courseClass);

        result.Should().Be(courseClass);
        _classRepoMock.Verify(x => x.AddAsync(courseClass, It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateClassAsync_UpdatesClass()
    {
        var existing = new CourseClass { ClassId = 1, ClassCode = "CS101", InstructorId = 2 };
        var updated = new CourseClass { ClassCode = "CS102", InstructorId = 2, CourseId = 1, Semester = "Fall 2024" };
        _classRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.UpdateClassAsync(1, updated);

        existing.ClassCode.Should().Be("CS102");
        _classRepoMock.Verify(x => x.Update(existing), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task DeleteClassAsync_DeletesClass()
    {
        var existing = new CourseClass { ClassId = 1, ClassCode = "CS101" };
        _classRepoMock.Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(existing);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.DeleteClassAsync(1);

        _classRepoMock.Verify(x => x.Remove(existing), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GetEnrollmentsByClassIdAsync_ReturnsEnrollments()
    {
        var enrollments = new List<Enrollment>
        {
            new() { EnrollmentId = 1, ClassId = 1, StudentId = 10 },
            new() { EnrollmentId = 2, ClassId = 1, StudentId = 11 }
        };
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(enrollments);

        var result = await _service.GetEnrollmentsByClassIdAsync(1);

        result.Should().HaveCount(2);
        result.First().StudentId.Should().Be(10);
    }

    [Fact]
    public async Task GradeStudentAsync_UpdatesEnrollment()
    {
        var enrollment = new Enrollment { EnrollmentId = 7, StudentId = 11, ClassId = 3 };
        _enrollmentRepoMock.Setup(x => x.GetByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(enrollment);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.GradeStudentAsync(7, 8.5);

        enrollment.Grade.Should().Be(8.5);
        enrollment.Status.Should().Be("Passed");
        _enrollmentRepoMock.Verify(x => x.Update(enrollment), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task GradeStudentAsync_WithFailingGrade_SetsStatusToFailed()
    {
        var enrollment = new Enrollment { EnrollmentId = 7, StudentId = 11, ClassId = 3 };
        _enrollmentRepoMock.Setup(x => x.GetByIdAsync(7, It.IsAny<CancellationToken>())).ReturnsAsync(enrollment);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.GradeStudentAsync(7, 4.5);

        enrollment.Grade.Should().Be(4.5);
        enrollment.Status.Should().Be("Failed");
    }
}
