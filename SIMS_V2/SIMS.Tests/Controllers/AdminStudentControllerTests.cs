using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Moq;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Controllers;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Models;

namespace SIMS.Tests.Controllers;

public class AdminStudentControllerTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IAdminService> _adminServiceMock = new();
    private readonly Mock<IStudentCourseRepository> _studentCourseRepositoryMock = new();
    private readonly Mock<IStudentRepository> _studentRepositoryMock = new();
    private readonly Mock<IGenericRepository<AcademicProgram>> _programRepositoryMock = new();
    private readonly Mock<ICourseRepository> _courseRepositoryMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IGenericRepository<Role>> _roleRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

    private readonly AdminStudentController _controller;

    public AdminStudentControllerTests()
    {
        _unitOfWorkMock.SetupGet(x => x.StudentCourses).Returns(_studentCourseRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.Students).Returns(_studentRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.AcademicPrograms).Returns(_programRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.Courses).Returns(_courseRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.Users).Returns(_userRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.Roles).Returns(_roleRepositoryMock.Object);
        _roleRepositoryMock
            .Setup(x => x.GetAllAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role>
            {
                new() { RoleId = 1, RoleName = "Admin" },
                new() { RoleId = 2, RoleName = "User" },
                new() { RoleId = 3, RoleName = "Lecturer" }
            });

        _controller = new AdminStudentController(_adminServiceMock.Object, _unitOfWorkMock.Object, _passwordHasherMock.Object)
        {
            TempData = new TempDataDictionary(new DefaultHttpContext(), Mock.Of<ITempDataProvider>())
        };
    }

    [Fact]
    public async Task MarkCompleted_ShouldUpdateStatusAndRedirect_WhenEnrollmentExists()
    {
        var enrollment = new StudentCourse
        {
            StudentCourseId = 10,
            StudentId = 5,
            CourseId = 3,
            Semester = "2026-S1",
            Status = "ENROLLED"
        };

        _studentCourseRepositoryMock
            .Setup(x => x.GetByIdAsync(10, It.IsAny<CancellationToken>()))
            .ReturnsAsync(enrollment);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _controller.MarkCompleted(10, 5, true, CancellationToken.None);

        enrollment.Status.Should().Be("COMPLETED");
        _studentCourseRepositoryMock.Verify(x => x.Update(enrollment), Times.Once);
        _unitOfWorkMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

        var redirect = result.Should().BeOfType<RedirectToActionResult>().Subject;
        redirect.ActionName.Should().Be("StudentDetails");
        redirect.RouteValues!["id"].Should().Be(5);
        redirect.RouteValues["onlyEnrolled"].Should().Be(true);
    }

    [Fact]
    public async Task StudentDetails_ShouldFilterOnlyEnrolled_AndCalculateTuitionTotals()
    {
        _studentRepositoryMock
            .Setup(x => x.GetByIdAsync(1, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Student { StudentId = 1, ProgramId = 2, FirstName = "Lan", LastName = "Anh" });

        _programRepositoryMock
            .Setup(x => x.GetByIdAsync(2, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new AcademicProgram { ProgramId = 2, ProgramName = "Software Engineering" });

        _studentCourseRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<StudentCourse, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<StudentCourse>
            {
                new() { StudentCourseId = 101, StudentId = 1, CourseId = 11, Semester = "2026-S1", Status = "ENROLLED" },
                new() { StudentCourseId = 102, StudentId = 1, CourseId = 12, Semester = "2026-S1", Status = "COMPLETED" }
            });

        _courseRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Course, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Course>
            {
                new() { CourseId = 11, CourseName = "C#", Credits = 15, Price = 100m, ProgramId = 2 },
                new() { CourseId = 12, CourseName = "SQL", Credits = 15, Price = 150m, ProgramId = 2 }
            });

        var result = await _controller.StudentDetails(1, true, CancellationToken.None);

        var view = result.Should().BeOfType<ViewResult>().Subject;
        var model = view.Model.Should().BeOfType<StudentDetailsViewModel>().Subject;

        model.OnlyEnrolledFilter.Should().BeTrue();
        model.EnrolledCourses.Should().HaveCount(1);
        model.EnrolledCourses[0].Status.Should().Be("ENROLLED");
        model.TotalRegisteredTuition.Should().Be(250m);
        model.TotalDisplayedTuition.Should().Be(100m);
    }

    [Fact]
    public async Task Lecturers_ShouldReturnOnlyUsersAssignedToLecturerRole()
    {
        _roleRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Role, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role> { new() { RoleId = 3, RoleName = "Lecturer" } });

        _userRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>
            {
                new() { UserId = 8, Username = "lect1", Email = "lect1@test.com", RoleId = 3, IsActive = true },
                new() { UserId = 9, Username = "lect2", Email = "lect2@test.com", RoleId = 3, IsActive = true }
            });

        _userRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User> {
                new() { UserId = 8, Username = "lect1", Email = "lect1@test.com", RoleId = 3, IsActive = true },
                new() { UserId = 9, Username = "lect2", Email = "lect2@test.com", RoleId = 3, IsActive = true }
            });

        var result = await _controller.Lecturers(CancellationToken.None);

        var view = result.Should().BeOfType<ViewResult>().Subject;
        var model = view.Model.Should().BeAssignableTo<IEnumerable<User>>().Subject;
        model.Should().HaveCount(2);
    }

    [Fact]
    public async Task CreateLecturer_ShouldHashPasswordAndAssignLecturerRole()
    {
        _roleRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Role, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role> { new() { RoleId = 3, RoleName = "Lecturer" } });

        _userRepositoryMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());

        _passwordHasherMock.Setup(x => x.Hash("lecturer123")).Returns("hashed-pass");

        var model = new LecturerFormViewModel
        {
            Username = "newlecturer",
            Email = "newlecturer@test.com",
            Password = "lecturer123",
            IsActive = true
        };

        var result = await _controller.CreateLecturer(model, CancellationToken.None);

        result.Should().BeOfType<RedirectToActionResult>();
        _userRepositoryMock.Verify(x => x.AddAsync(
            It.Is<User>(u =>
                u.Username == "newlecturer" &&
                u.Email == "newlecturer@test.com" &&
                u.RoleId == 3 &&
                u.IsActive &&
                u.PasswordHash == "hashed-pass"),
            It.IsAny<CancellationToken>()), Times.Once);
    }
}
