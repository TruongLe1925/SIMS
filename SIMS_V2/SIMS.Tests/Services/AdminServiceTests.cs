using FluentAssertions;
using Moq;
using SIMS_V2.Application.DTOs.Admin;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS.Tests.Services;

public class AdminServiceTests
{
    private readonly Mock<IUnitOfWork> _unitOfWorkMock = new();
    private readonly Mock<IUserRepository> _userRepositoryMock = new();

    private readonly AdminService _service;

    public AdminServiceTests()
    {
        _unitOfWorkMock.SetupGet(x => x.Users).Returns(_userRepositoryMock.Object);
        _service = new AdminService(_unitOfWorkMock.Object);
    }

    [Fact]
    public async Task HandleUserApprovalAsync_ShouldSetIsActiveTrue_WhenApproveIsTrue()
    {
        var user = new User { UserId = 5, Username = "student1", IsActive = false };
        _userRepositoryMock.Setup(x => x.GetByIdAsync(5, It.IsAny<CancellationToken>())).ReturnsAsync(user);
        _unitOfWorkMock.Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);

        var result = await _service.HandleUserApprovalAsync(new ApprovalRequestDto { UserId = 5, Approve = true });

        result.Succeeded.Should().BeTrue();
        user.IsActive.Should().BeTrue();
        _userRepositoryMock.Verify(x => x.Update(user), Times.Once);
    }

    [Fact]
    public async Task HandleUserApprovalAsync_ShouldThrowKeyNotFound_WhenUserDoesNotExist()
    {
        _userRepositoryMock.Setup(x => x.GetByIdAsync(999, It.IsAny<CancellationToken>())).ReturnsAsync((User?)null);

        var act = async () => await _service.HandleUserApprovalAsync(new ApprovalRequestDto { UserId = 999, Approve = true });

        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage("*999*");
    }

    [Fact]
    public async Task GetPendingUsersAsync_ShouldReturnOnlyPendingUsers()
    {
        _userRepositoryMock.Setup(x => x.GetPendingApprovalUsersAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<User>
            {
                new() { UserId = 1, Username = "u1", Email = "u1@btec.edu.vn", IsActive = false },
                new() { UserId = 2, Username = "u2", Email = "u2@btec.edu.vn", IsActive = false }
            });

        var result = await _service.GetPendingUsersAsync();

        result.Should().HaveCount(2);
        result.Should().OnlyContain(x => x.IsActive == false);
    }
}
