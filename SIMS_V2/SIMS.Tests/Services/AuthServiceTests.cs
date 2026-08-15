using FluentAssertions;
using Moq;
using SIMS_V2.Application.DTOs.Auth;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Application.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS.Tests.Services;

public class AuthServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();
    private readonly Mock<IStudentRepository> _studentRepositoryMock = new();
    private readonly Mock<IGenericRepository<Role>> _roleRepositoryMock = new();
    private readonly Mock<IPasswordHasher> _passwordHasherMock = new();

    private readonly AuthService _service;

    public AuthServiceTests()
    {
        _unitOfWorkMock.SetupGet(x => x.Users).Returns(_userRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.Students).Returns(_studentRepositoryMock.Object);
        _unitOfWorkMock.SetupGet(x => x.Roles).Returns(_roleRepositoryMock.Object);

        _service = new AuthService(_unitOfWorkMock.Object, _passwordHasherMock.Object);
    }

    [Fact]
    public async Task LoginAsync_ShouldSucceed_WhenCredentialsAreValidAndUserIsActive()
    {
        var user = new User
        {
            UserId = 10,
            Username = "namnv",
            PasswordHash = "hashed",
            Email = "nam@btec.edu.vn",
            IsActive = true,
            Role = new Role { RoleName = "User" }
        };

        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("namnv", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(x => x.Verify("123123", "hashed")).Returns(true);

        var result = await _service.LoginAsync(new LoginRequestDto { Username = "namnv", Password = "123123" });

        result.Succeeded.Should().BeTrue();
        result.Message.Should().Be("Login successful.");
    }

    [Fact]
    public async Task LoginAsync_ShouldNormalizeAdminRole_WhenDatabaseRoleHasDifferentCasingOrSpaces()
    {
        var user = new User
        {
            UserId = 12,
            Username = "admin_main",
            PasswordHash = "hashed",
            Email = "admin@btec.edu.vn",
            IsActive = true,
            Role = new Role { RoleName = "  ADMIN  " }
        };

        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("admin_main", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(x => x.Verify("123123", "hashed")).Returns(true);

        var result = await _service.LoginAsync(new LoginRequestDto { Username = "admin_main", Password = "123123" });

        result.Succeeded.Should().BeTrue();
        result.RoleName.Should().Be("Admin");
    }

    [Fact]
    public async Task LoginAsync_ShouldBlock_WhenUserIsInactive()
    {
        var user = new User
        {
            UserId = 11,
            Username = "huyen.tran",
            PasswordHash = "hashed",
            IsActive = false,
            Role = new Role { RoleName = "User" }
        };

        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("huyen.tran", It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);
        _passwordHasherMock.Setup(x => x.Verify("123123", "hashed")).Returns(true);

        var result = await _service.LoginAsync(new LoginRequestDto { Username = "huyen.tran", Password = "123123" });

        result.Succeeded.Should().BeFalse();
        result.Message.Should().Be("Your account is pending Admin approval.");
    }

    [Fact]
    public async Task LoginAsync_ShouldFail_WhenCredentialsAreInvalid()
    {
        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("invalid", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);

        var result = await _service.LoginAsync(new LoginRequestDto { Username = "invalid", Password = "bad" });

        result.Succeeded.Should().BeFalse();
        result.Message.Should().Be("Invalid username or password.");
    }

    [Fact]
    public async Task RegisterAsync_ShouldHashPassword_AndCreateUserAndStudent()
    {
        User? addedUser = null;

        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("newuser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _userRepositoryMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());
        _roleRepositoryMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Role, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role> { new() { RoleId = 2, RoleName = "User" } });
        _passwordHasherMock.Setup(x => x.Hash("123123")).Returns("hashed-123123");

        _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((u, _) =>
            {
                u.UserId = 99;
                addedUser = u;
            })
            .Returns(Task.CompletedTask);

        _studentRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var response = await _service.RegisterAsync(new RegisterRequestDto
        {
            Username = "newuser",
            Password = "123123",
            Email = "new@btec.edu.vn",
            FirstName = "New",
            LastName = "User",
            ProgramId = 1
        });

        response.Succeeded.Should().BeTrue();
        addedUser.Should().NotBeNull();
        addedUser!.PasswordHash.Should().Be("hashed-123123");
        addedUser.IsActive.Should().BeFalse();
        addedUser.RoleId.Should().Be(2);
        _passwordHasherMock.Verify(x => x.Hash("123123"), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_ShouldUseStudentRole_WhenUserRoleNameIsStudent()
    {
        User? addedUser = null;

        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("studentuser", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _userRepositoryMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());
        _roleRepositoryMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Role, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role> { new() { RoleId = 3, RoleName = "Student" } });
        _passwordHasherMock.Setup(x => x.Hash("123123")).Returns("hashed-123123");

        _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((u, _) => addedUser = u)
            .Returns(Task.CompletedTask);

        _studentRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var response = await _service.RegisterAsync(new RegisterRequestDto
        {
            Username = "studentuser",
            Password = "123123",
            Email = "studentuser@btec.edu.vn",
            FirstName = "Student",
            LastName = "User",
            ProgramId = 1
        });

        response.Succeeded.Should().BeTrue();
        addedUser.Should().NotBeNull();
        addedUser!.RoleId.Should().Be(3);
        addedUser.IsActive.Should().BeFalse();
    }

    [Fact]
    public async Task RegisterAsync_ShouldCreateUserRole_WhenNoLearnerRoleExists()
    {
        Role? addedRole = null;
        User? addedUser = null;

        _userRepositoryMock.Setup(x => x.GetByUsernameAsync("newlearner", It.IsAny<CancellationToken>()))
            .ReturnsAsync((User?)null);
        _userRepositoryMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<User, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>());
        _roleRepositoryMock.Setup(x => x.FindAsync(It.IsAny<System.Linq.Expressions.Expression<Func<Role, bool>>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<Role>());

        _roleRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Role>(), It.IsAny<CancellationToken>()))
            .Callback<Role, CancellationToken>((r, _) =>
            {
                r.RoleId = 2;
                addedRole = r;
            })
            .Returns(Task.CompletedTask);

        _passwordHasherMock.Setup(x => x.Hash("123123")).Returns("hashed-123123");

        _userRepositoryMock.Setup(x => x.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Callback<User, CancellationToken>((u, _) => addedUser = u)
            .Returns(Task.CompletedTask);

        _studentRepositoryMock.Setup(x => x.AddAsync(It.IsAny<Student>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var response = await _service.RegisterAsync(new RegisterRequestDto
        {
            Username = "newlearner",
            Password = "123123",
            Email = "newlearner@btec.edu.vn",
            FirstName = "New",
            LastName = "Learner",
            ProgramId = 1
        });

        response.Succeeded.Should().BeTrue();
        addedRole.Should().NotBeNull();
        addedRole!.RoleName.Should().Be("User");
        addedUser.Should().NotBeNull();
        addedUser!.RoleId.Should().Be(2);
        _roleRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Role>(), It.IsAny<CancellationToken>()), Times.Once);
    }
}
