using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SIMS.Tests.Helpers;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;
using System.Net.Http.Json;
using Xunit;

namespace SIMS.Tests.E2E;

public class AuthE2ETests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly CustomWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuthE2ETests(CustomWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task LoginE2E_ShouldAuthenticateAndRedirectToStudentPage()
    {
        // Arrange
        await SeedDatabaseAsync();
        
        var loginData = new Dictionary<string, string>
        {
            { "Username", "teststudent" },
            { "Password", "TestPassword123!" }
        };

        // Act
        var response = await _client.PostAsync("/Auth/Login", new FormUrlEncodedContent(loginData));

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/Student/Index");
        
        // Verify authentication cookie is set
        var cookies = response.Headers.GetValues("Set-Cookie");
        cookies.Should().NotBeEmpty();
        cookies.Any(c => c.Contains(".AspNetCore.Cookies")).Should().BeTrue();
    }

    [Fact]
    public async Task LoginE2E_ShouldRedirectAdminToDashboard()
    {
        // Arrange
        await SeedDatabaseAsync();
        
        var loginData = new Dictionary<string, string>
        {
            { "Username", "testadmin" },
            { "Password", "AdminPassword123!" }
        };

        // Act
        var response = await _client.PostAsync("/Auth/Login", new FormUrlEncodedContent(loginData));

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/AdminStudent/Dashboard");
    }

    [Fact]
    public async Task LoginE2E_ShouldRedirectLecturerToCourseManage()
    {
        // Arrange
        await SeedDatabaseAsync();
        
        var loginData = new Dictionary<string, string>
        {
            { "Username", "testlecturer" },
            { "Password", "LecturerPassword123!" }
        };

        // Act
        var response = await _client.PostAsync("/Auth/Login", new FormUrlEncodedContent(loginData));

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/Course/Manage");
    }

    [Fact]
    public async Task LoginE2E_ShouldFailWithInvalidCredentials()
    {
        // Arrange
        await SeedDatabaseAsync();
        
        var loginData = new Dictionary<string, string>
        {
            { "Username", "teststudent" },
            { "Password", "WrongPassword" }
        };

        // Act
        var response = await _client.PostAsync("/Auth/Login", new FormUrlEncodedContent(loginData));

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Invalid username or password");
    }

    [Fact]
    public async Task LoginE2E_ShouldFailWithInactiveAccount()
    {
        // Arrange
        await SeedDatabaseAsync();
        
        var loginData = new Dictionary<string, string>
        {
            { "Username", "inactivestudent" },
            { "Password", "TestPassword123!" }
        };

        // Act
        var response = await _client.PostAsync("/Auth/Login", new FormUrlEncodedContent(loginData));

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        
        var content = await response.Content.ReadAsStringAsync();
        content.Should().Contain("Your account is pending Admin approval");
    }

    [Fact]
    public async Task ProtectedStudentEndpoint_ShouldRedirectToLoginWhenNotAuthenticated()
    {
        // Act
        var response = await _client.GetAsync("/Student/Index");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Redirect);
        response.Headers.Location.Should().NotBeNull();
        response.Headers.Location!.ToString().Should().Contain("/Auth/Login");
    }

    [Fact]
    public async Task ProtectedStudentEndpoint_ShouldAllowAccessWhenAuthenticated()
    {
        // Arrange
        await SeedDatabaseAsync();
        await AuthenticateAsync("teststudent", "TestPassword123!");

        // Act
        var response = await _client.GetAsync("/Student/Index");

        // Assert
        response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
        var content = await response.Content.ReadAsStringAsync();
        content.Should().NotBeEmpty();
    }

    private async Task SeedDatabaseAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<SimsDbContext>();
        
        db.Database.EnsureDeleted();
        db.Database.EnsureCreated();

        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        // Create roles
        var adminRole = new Role { RoleName = "Admin" };
        var lecturerRole = new Role { RoleName = "Lecturer" };
        var userRole = new Role { RoleName = "User" };
        
        db.Roles.AddRange(adminRole, lecturerRole, userRole);
        await db.SaveChangesAsync();

        // Create academic program
        var program = new AcademicProgram
        {
            ProgramName = "Computer Science",
            Description = "CS Program"
        };
        db.AcademicPrograms.Add(program);
        await db.SaveChangesAsync();

        // Create users
        var adminUser = new User
        {
            Username = "testadmin",
            PasswordHash = passwordHasher.Hash("AdminPassword123!"),
            Email = "admin@test.com",
            IsActive = true,
            RoleId = adminRole.RoleId
        };

        var lecturerUser = new User
        {
            Username = "testlecturer",
            PasswordHash = passwordHasher.Hash("LecturerPassword123!"),
            Email = "lecturer@test.com",
            IsActive = true,
            RoleId = lecturerRole.RoleId
        };

        var studentUser = new User
        {
            Username = "teststudent",
            PasswordHash = passwordHasher.Hash("TestPassword123!"),
            Email = "student@test.com",
            IsActive = true,
            RoleId = userRole.RoleId
        };

        var inactiveStudentUser = new User
        {
            Username = "inactivestudent",
            PasswordHash = passwordHasher.Hash("TestPassword123!"),
            Email = "inactive@test.com",
            IsActive = false,
            RoleId = userRole.RoleId
        };

        db.Users.AddRange(adminUser, lecturerUser, studentUser, inactiveStudentUser);
        await db.SaveChangesAsync();

        // Create student profile
        var student = new Student
        {
            FirstName = "Test",
            LastName = "Student",
            DateOfBirth = new DateTime(2000, 1, 1),
            Address = "Test Address",
            ProgramId = program.ProgramId,
            UserId = studentUser.UserId
        };

        var inactiveStudent = new Student
        {
            FirstName = "Inactive",
            LastName = "Student",
            DateOfBirth = new DateTime(2000, 1, 1),
            Address = "Test Address",
            ProgramId = program.ProgramId,
            UserId = inactiveStudentUser.UserId
        };

        db.Students.AddRange(student, inactiveStudent);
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
        response.EnsureSuccessStatusCode();
    }
}
