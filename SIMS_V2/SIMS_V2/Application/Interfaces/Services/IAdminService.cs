using SIMS_V2.Application.DTOs.Admin;
using SIMS_V2.Application.DTOs.Common;

namespace SIMS_V2.Application.Interfaces.Services;

public interface IAdminService
{
    Task<IReadOnlyList<PendingUserDto>> GetPendingUsersAsync(CancellationToken cancellationToken = default);
    Task<ServiceResultDto> HandleUserApprovalAsync(ApprovalRequestDto request, CancellationToken cancellationToken = default);
}
