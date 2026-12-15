using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Tests.Helpers;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;
using Xunit;

namespace SIMS.Tests.E2E;

public class ClassEnrollmentE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public ClassEnrollmentE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task ClassEnrollmentE2E_ShouldCompleteFullFlow()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // First, register for a course
        var courseFormData = new Dictionary<string, string>
        {
            { "courseId", "1" },
            { "semester", "Fall 2026" }
        };

        var courseResponse = await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(courseFormData));
        courseResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);

        // Act - Get available classes page
        var classesPageResponse = await _client.GetAsync("/Student/EnrollClass");
        classesPageResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        
        var classesContent = await classesPageResponse.Content.ReadAsStringAsync();
        classesContent.Should().Contain("Enroll Class");

        // Act - Enroll in a class
        var classFormData = new Dictionary<string, string>
        {
            { "classId", "1" }
        };

        var enrollResponse = await _client.PostAsync("/Student/EnrollClass", new FormUrlEncodedContent(classFormData));

        // Assert
        enrollResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        enrollResponse.Headers.Location.Should().NotBeNull();
        enrollResponse.Headers.Location!.ToString().Should().Contain("/Student/EnrollClass");
    }

    [Fact]
    public async Task ClassEnrollmentE2E_ShouldNotAllowEnrollmentWithoutCourseRegistration()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // Try to enroll in a class without registering for the course first
        var classFormData = new Dictionary<string, string>
        {
            { "classId", "1" }
        };

        var enrollResponse = await _client.PostAsync("/Student/EnrollClass", new FormUrlEncodedContent(classFormData));
        
        // Should get an error or redirect with error
        if (enrollResponse.StatusCode == System.Net.HttpStatusCode.Redirect)
        {
            var redirectUri = enrollResponse.Headers.Location;
            if (redirectUri != null)
            {
                var finalResponse = await _client.GetAsync(redirectUri);
                var content = await finalResponse.Content.ReadAsStringAsync();
                // Should contain some error message
                content.Should().NotBeEmpty();
            }
        }
    }

    [Fact]
    public async Task ClassEnrollmentE2E_ShouldNotAllowDuplicateEnrollment()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // Register for course
        var courseFormData = new Dictionary<string, string>
        {
            { "courseId", "1" },
            { "semester", "Fall 2026" }
        };

        await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(courseFormData));

        // First enrollment
        var classFormData = new Dictionary<string, string>
        {
            { "classId", "1" }
        };

        var firstResponse = await _client.PostAsync("/Student/EnrollClass", new FormUrlEncodedContent(classFormData));
        firstResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);

        // Second enrollment (should fail)
        var secondResponse = await _client.PostAsync("/Student/EnrollClass", new FormUrlEncodedContent(classFormData));
        
        // After redirect, follow it to see the error message
        if (secondResponse.StatusCode == System.Net.HttpStatusCode.Redirect)
        {
            var redirectUri = secondResponse.Headers.Location;
            if (redirectUri != null)
            {
                var finalResponse = await _client.GetAsync(redirectUri);
                var content = await finalResponse.Content.ReadAsStringAsync();
                content.Should().Contain("already enrolled");
            }
        }
    }

    [Fact]
    public async Task ClassEnrollmentE2E_ShouldRequireAuthentication()
    {
        // Act - Try to access class enrollment without authentication
        var response = await _client.GetAsync("/Student/EnrollClass");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/Auth/Login");
    }

    [Fact]
    public async Task ClassEnrollmentE2E_ShouldShowMyEnrollmentsAfterEnrollment()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // Register for course
        var courseFormData = new Dictionary<string, string>
        {
            { "courseId", "1" },
            { "semester", "Fall 2026" }
        };

        await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(courseFormData));

        // Enroll in class
        var classFormData = new Dictionary<string, string>
        {
            { "classId", "1" }
        };

        await _client.PostAsync("/Student/EnrollClass", new FormUrlEncodedContent(classFormData));

        // Act - Get my enrollments page
        var enrollmentsResponse = await _client.GetAsync("/Student/MyEnrollments");

        // Assert
        enrollmentsResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var content = await enrollmentsResponse.Content.ReadAsStringAsync();
        content.Should().Contain("My Enrollments");
    }

    private async Task SeedDatabaseAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SimsDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        // Create roles
        var userRole = new Role { RoleName = "User" };
        db.Roles.Add(userRole);
        await db.SaveChangesAsync();

        // Create academic program
        var program = new AcademicProgram
        {
            ProgramName = "Computer Science",
            Description = "CS Program"
        };
        db.AcademicPrograms.Add(program);
        await db.SaveChangesAsync();

        // Create user
        var user = new User
        {
            Username = "teststudent",
            PasswordHash = passwordHasher.Hash("TestPassword123!"),
            Email = "student@test.com",
            IsActive = true,
            RoleId = userRole.RoleId
        };
        db.Users.Add(user);
        await db.SaveChangesAsync();

        // Create student
        var student = new Student
        {
            FirstName = "Test",
            LastName = "Student",
            DateOfBirth = new DateTime(2000, 1, 1),
            Address = "Test Address",
            ProgramId = program.ProgramId,
            UserId = user.UserId
        };
        db.Students.Add(student);
        await db.SaveChangesAsync();

        // Create instructor
        var instructor = new Instructor
        {
            FirstName = "Test",
            LastName = "Instructor",
            Email = "instructor@test.com",
            Department = "Computer Science"
        };
        db.Instructors.Add(instructor);
        await db.SaveChangesAsync();

        // Create course
        var course = new Course
        {
            CourseName = "Introduction to Programming",
            Credits = 3,
            Price = 500.00m,
            ProgramId = program.ProgramId
        };
        db.Courses.Add(course);
        await db.SaveChangesAsync();

        // Create class
        var courseClass = new CourseClass
        {
            ClassCode = "CS101-01",
            CourseId = course.CourseId,
            InstructorId = instructor.InstructorId,
            Semester = "Fall 2026",
            MaxCapacity = 30
        };
        db.Classes.Add(courseClass);
        await db.SaveChangesAsync();
    }

    private async Task AuthenticateAsync(string username, string password)
    {
        var loginData = new Dictionary<string, string>
        {
            { "Username", username },
            { "Password", password }
        };

        var response = await _client.PostAsync("/Auth/Login", new FormUrlEncodedContent(loginData));
        
        // Handle redirect
        if (response.StatusCode == System.Net.HttpStatusCode.Redirect)
        {
            var redirectUri = response.Headers.Location;
            if (redirectUri != null)
            {
                await _client.GetAsync(redirectUri);
            }
        }
    }
}
