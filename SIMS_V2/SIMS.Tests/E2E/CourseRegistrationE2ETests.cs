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

public class CourseRegistrationE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public CourseRegistrationE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task CourseRegistrationE2E_ShouldCompleteFullFlow()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // Act - Get available courses page
        var coursesPageResponse = await _client.GetAsync("/Student/RegisterCourse");
        coursesPageResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        
        var coursesContent = await coursesPageResponse.Content.ReadAsStringAsync();
        coursesContent.Should().Contain("Register Course");

        // Act - Register for a course
        var formData = new Dictionary<string, string>
        {
            { "courseId", "1" },
            { "semester", "Fall 2026" }
        };

        var registerResponse = await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(formData));

        // Assert
        registerResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        registerResponse.Headers.Location.Should().NotBeNull();
        registerResponse.Headers.Location!.ToString().Should().Contain("/Student/RegisterCourse");
    }

    [Fact]
    public async Task CourseRegistrationE2E_ShouldNotAllowDuplicateRegistration()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // First registration
        var formData = new Dictionary<string, string>
        {
            { "courseId", "1" },
            { "semester", "Fall 2026" }
        };

        var firstResponse = await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(formData));
        firstResponse.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);

        // Second registration (should fail)
        var secondResponse = await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(formData));
        
        // After redirect, follow it to see the error message
        if (secondResponse.StatusCode == System.Net.HttpStatusCode.Redirect)
        {
            var redirectUri = secondResponse.Headers.Location;
            if (redirectUri != null)
            {
                var finalResponse = await _client.GetAsync(redirectUri);
                var content = await finalResponse.Content.ReadAsStringAsync();
                content.Should().Contain("already registered");
            }
        }
    }

    [Fact]
    public async Task CourseRegistrationE2E_ShouldRequireAuthentication()
    {
        // Act - Try to access course registration without authentication
        var response = await _client.GetAsync("/Student/RegisterCourse");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/Auth/Login");
    }

    [Fact]
    public async Task CourseRegistrationE2E_ShouldShowAvailableCoursesOnly()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // Act - Register for course 1
        var formData = new Dictionary<string, string>
        {
            { "courseId", "1" },
            { "semester", "Fall 2026" }
        };

        await _client.PostAsync("/Student/RegisterCourse", new FormUrlEncodedContent(formData));

        // Get courses page again
        var coursesPageResponse = await _client.GetAsync("/Student/RegisterCourse");
        var content = await coursesPageResponse.Content.ReadAsStringAsync();

        // Assert - Course 1 should not be shown (already registered)
        // Course 2 should still be shown
        content.Should().NotContain("courseId=\"1\"");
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

        // Create courses
        var course1 = new Course
        {
            CourseName = "Introduction to Programming",
            Credits = 3,
            Price = 500.00m,
            ProgramId = program.ProgramId
        };

        var course2 = new Course
        {
            CourseName = "Data Structures",
            Credits = 4,
            Price = 600.00m,
            ProgramId = program.ProgramId
        };

        db.Courses.AddRange(course1, course2);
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
