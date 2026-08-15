using FluentAssertions;
using Moq;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS.Tests.Services;

public class StudentServiceTests
{
    private readonly Mock<IUnitOfWork> _uowMock = new();
    private readonly Mock<IStudentCourseRepository> _studentCourseRepoMock = new();
    private readonly Mock<IEnrollmentRepository> _enrollmentRepoMock = new();
    private readonly Mock<IClassRepository> _classRepoMock = new();

    private readonly StudentService _service;

    public StudentServiceTests()
    {
        _uowMock.SetupGet(x => x.StudentCourses).Returns(_studentCourseRepoMock.Object);
        _uowMock.SetupGet(x => x.Enrollments).Returns(_enrollmentRepoMock.Object);
        _uowMock.SetupGet(x => x.Classes).Returns(_classRepoMock.Object);

        _service = new StudentService(_uowMock.Object);
    }

    [Fact]
    public async Task RegisterForCourseAsync_AddsStudentCourse()
    {
        _studentCourseRepoMock.Setup(x => x.GetByStudentCourseAsync(1, 101, It.IsAny<CancellationToken>())).ReturnsAsync((StudentCourse?)null);
        _studentCourseRepoMock.Setup(x => x.AddAsync(It.IsAny<StudentCourse>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.RegisterForCourseAsync(1, 101, "Fall 2024");

        _studentCourseRepoMock.Verify(x => x.AddAsync(It.Is<StudentCourse>(sc => sc.StudentId == 1 && sc.CourseId == 101 && sc.Semester == "Fall 2024"), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task RegisterForCourseAsync_WhenAlreadyRegistered_ThrowsException()
    {
        var existing = new StudentCourse { StudentCourseId = 1, StudentId = 1, CourseId = 101 };
        _studentCourseRepoMock.Setup(x => x.GetByStudentCourseAsync(1, 101, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var act = async () => await _service.RegisterForCourseAsync(1, 101, "Fall 2024");

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Student already registered for this course");
    }

    [Fact]
    public async Task EnrollInClassAsync_AddsEnrollment()
    {
        _enrollmentRepoMock.Setup(x => x.GetByStudentClassAsync(1, 201, It.IsAny<CancellationToken>())).ReturnsAsync((Enrollment?)null);
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(201, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Enrollment>());
        
        var courseClass = new CourseClass { ClassId = 201, MaxCapacity = 40 };
        _classRepoMock.Setup(x => x.GetByIdAsync(201, It.IsAny<CancellationToken>())).ReturnsAsync(courseClass);
        
        _enrollmentRepoMock.Setup(x => x.AddAsync(It.IsAny<Enrollment>(), It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
        _uowMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        await _service.EnrollInClassAsync(1, 201);

        _enrollmentRepoMock.Verify(x => x.AddAsync(It.Is<Enrollment>(e => e.StudentId == 1 && e.ClassId == 201), It.IsAny<CancellationToken>()), Times.Once);
        _uowMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task EnrollInClassAsync_WhenAlreadyEnrolled_ThrowsException()
    {
        var existing = new Enrollment { EnrollmentId = 1, StudentId = 1, ClassId = 201 };
        _enrollmentRepoMock.Setup(x => x.GetByStudentClassAsync(1, 201, It.IsAny<CancellationToken>())).ReturnsAsync(existing);

        var act = async () => await _service.EnrollInClassAsync(1, 201);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Student already enrolled in class");
    }

    [Fact]
    public async Task EnrollInClassAsync_WhenClassFull_ThrowsException()
    {
        _enrollmentRepoMock.Setup(x => x.GetByStudentClassAsync(1, 201, It.IsAny<CancellationToken>())).ReturnsAsync((Enrollment?)null);
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(201, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Enrollment> { new(), new() });
        
        var courseClass = new CourseClass { ClassId = 201, MaxCapacity = 2 };
        _classRepoMock.Setup(x => x.GetByIdAsync(201, It.IsAny<CancellationToken>())).ReturnsAsync(courseClass);

        var act = async () => await _service.EnrollInClassAsync(1, 201);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("Class is full");
    }

    [Fact]
    public async Task GetEnrollmentsAsync_ReturnsEnrollments()
    {
        var enrollments = new List<Enrollment>
        {
            new() { EnrollmentId = 1, StudentId = 1, ClassId = 201 },
            new() { EnrollmentId = 2, StudentId = 1, ClassId = 202 }
        };
        _enrollmentRepoMock.Setup(x => x.FindAsync(e => e.StudentId == 1, It.IsAny<CancellationToken>())).ReturnsAsync(enrollments);

        var result = await _service.GetEnrollmentsAsync(1);

        result.Should().HaveCount(2);
        result.First().ClassId.Should().Be(201);
    }

    [Fact]
    public async Task GetStudentCoursesAsync_ReturnsStudentCourses()
    {
        var studentCourses = new List<StudentCourse>
        {
            new() { StudentCourseId = 1, StudentId = 1, CourseId = 101, Semester = "Fall 2024" },
            new() { StudentCourseId = 2, StudentId = 1, CourseId = 102, Semester = "Spring 2025" }
        };
        _studentCourseRepoMock.Setup(x => x.GetByStudentIdAsync(1, It.IsAny<CancellationToken>())).ReturnsAsync(studentCourses);

        var result = await _service.GetStudentCoursesAsync(1);

        result.Should().HaveCount(2);
        result.First().CourseId.Should().Be(101);
    }

    [Fact]
    public async Task GetAvailableClassesAsync_ReturnsAvailableClasses()
    {
        var classes = new List<CourseClass>
        {
            new() { ClassId = 201, CourseId = 101, MaxCapacity = 40 },
            new() { ClassId = 202, CourseId = 101, MaxCapacity = 40 }
        };
        _classRepoMock.Setup(x => x.FindAsync(c => c.CourseId == 101, It.IsAny<CancellationToken>())).ReturnsAsync(classes);
        
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(201, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Enrollment>());
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(202, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Enrollment>());

        var result = await _service.GetAvailableClassesAsync(101);

        result.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetAvailableClassesAsync_WhenClassFull_ExcludesFromClass()
    {
        var classes = new List<CourseClass>
        {
            new() { ClassId = 201, CourseId = 101, MaxCapacity = 1 },
            new() { ClassId = 202, CourseId = 101, MaxCapacity = 1 }
        };
        _classRepoMock.Setup(x => x.FindAsync(c => c.CourseId == 101, It.IsAny<CancellationToken>())).ReturnsAsync(classes);
        
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(201, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Enrollment>());
        _enrollmentRepoMock.Setup(x => x.GetByClassIdAsync(202, It.IsAny<CancellationToken>())).ReturnsAsync(new List<Enrollment> { new() });

        var result = await _service.GetAvailableClassesAsync(101);

        result.Should().HaveCount(1);
        result.First().ClassId.Should().Be(201);
    }
}
