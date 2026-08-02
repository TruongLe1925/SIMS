using SIMS_V2.Application.DTOs.Admin;
using SIMS_V2.Application.DTOs.Common;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Services;

namespace SIMS_V2.Application.Services;

public class AdminService(IUnitOfWork unitOfWork) : IAdminService
{
    public async Task<IReadOnlyList<PendingUserDto>> GetPendingUsersAsync(CancellationToken cancellationToken = default)
    {
        var users = await unitOfWork.Users.GetPendingApprovalUsersAsync();
        return users.Select(u => new PendingUserDto
        {
            UserId = u.UserId,
            Username = u.Username,
            Email = u.Email,
            IsActive = u.IsActive
        }).ToList();
    }

    public async Task<ServiceResultDto> HandleUserApprovalAsync(ApprovalRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByIdAsync(request.UserId);
        if (user is null)
        {
            throw new KeyNotFoundException($"User with ID {request.UserId} was not found.");
        }

        user.IsActive = request.Approve;
        unitOfWork.Users.Update(user);
        await unitOfWork.SaveChangesAsync();

        return new ServiceResultDto
        {
            Succeeded = true,
            Message = request.Approve ? "User approved successfully." : "User rejected successfully."
        };
    }
}
