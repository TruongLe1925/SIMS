using System.Security.Claims;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Controllers;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Models;

namespace SIMS.Tests.Controllers;

public class CourseControllerTests
{
    [Fact]
    public async Task MyCourses_ShouldReturnEnrolledAndCompletedCourses_ForCurrentStudent()
    {
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var studentRepoMock = new Mock<IStudentRepository>();
        var studentCourseRepoMock = new Mock<IStudentCourseRepository>();
        var courseRepoMock = new Mock<ICourseRepository>();

        unitOfWorkMock.SetupGet(x => x.Students).Returns(studentRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.StudentCourses).Returns(studentCourseRepoMock.Object);
        unitOfWorkMock.SetupGet(x => x.Courses).Returns(courseRepoMock.Object);

        studentRepoMock
            .Setup(x => x.GetByUserIdAsync(99, It.IsAny<CancellationToken>()))
            .ReturnsAsync(new Student { StudentId = 10, ProgramId = 1, FirstName = "Ngoc", LastName = "Tran" });

        studentCourseRepoMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<StudentCourse, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<StudentCourse>
            {
                new() { StudentCourseId = 1, StudentId = 10, CourseId = 201, Semester = "2026-S1", Status = "ENROLLED" },
                new() { StudentCourseId = 2, StudentId = 10, CourseId = 202, Semester = "2026-S2", Status = "COMPLETED", Grade = 8.5 }
            });

        courseRepoMock
            .Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Course, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Course>
            {
                new() { CourseId = 201, CourseName = "Web", Credits = 15, Price = 120m, ProgramId = 1 },
                new() { CourseId = 202, CourseName = "Database", Credits = 15, Price = 180m, ProgramId = 1 }
            });

        var controller = new CourseController(unitOfWorkMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = BuildHttpContextWithUserId(99)
            }
        };

        var result = await controller.MyCourses(CancellationToken.None);

        var view = result.Should().BeOfType<ViewResult>().Subject;
        var model = view.Model.Should().BeOfType<StudentDetailsViewModel>().Subject;

        model.EnrolledCourses.Should().HaveCount(2);
        model.EnrolledCourses.Should().Contain(c => c.Status == "ENROLLED");
        model.EnrolledCourses.Should().Contain(c => c.Status == "COMPLETED");
        model.TotalRegisteredTuition.Should().Be(300m);
    }

    [Fact]
    public async Task MyCourses_ShouldReturnChallenge_WhenUserIdClaimIsMissing()
    {
        var unitOfWorkMock = new Mock<IUnitOfWork>();
        var controller = new CourseController(unitOfWorkMock.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity())
                }
            }
        };

        var result = await controller.MyCourses(CancellationToken.None);

        result.Should().BeOfType<ChallengeResult>();
    }

    private static DefaultHttpContext BuildHttpContextWithUserId(int userId)
    {
        var claims = new[] { new Claim(ClaimTypes.NameIdentifier, userId.ToString()) };
        var identity = new ClaimsIdentity(claims, "TestAuth");
        var principal = new ClaimsPrincipal(identity);

        return new DefaultHttpContext { User = principal };
    }
}
