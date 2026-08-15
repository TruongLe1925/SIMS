using SIMS_V2.Application.DTOs.Auth;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Application.Interfaces.Security;
using SIMS_V2.Application.Interfaces.Services;
using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Services;

public class AuthService(
    IUnitOfWork unitOfWork,
    IPasswordHasher passwordHasher) : IAuthService
{
    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto request, CancellationToken cancellationToken = default)
    {
        var user = await unitOfWork.Users.GetByUsernameAsync(request.Username, cancellationToken);
        if (user is null || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            return new AuthResponseDto { Succeeded = false, Message = "Invalid username or password." };
        }

        if (!user.IsActive)
        {
            return new AuthResponseDto { Succeeded = false, Message = "Your account is pending Admin approval." };
        }

        var dbRoleName = user.Role?.RoleName?.Trim();
        var roleName = string.Equals(dbRoleName, "Admin", StringComparison.OrdinalIgnoreCase)
            ? "Admin"
            : string.Equals(dbRoleName, "Lecturer", StringComparison.OrdinalIgnoreCase)
                ? "Lecturer"
                : "User";

        return new AuthResponseDto
        {
            Succeeded = true,
            Message = "Login successful.",
            UserId = user.UserId,
            Username = user.Username,
            RoleName = roleName
        };
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto request, CancellationToken cancellationToken = default)
    {
        var existingByUsername = await unitOfWork.Users.GetByUsernameAsync(request.Username, cancellationToken);
        if (existingByUsername is not null)
        {
            return new AuthResponseDto { Succeeded = false, Message = "Username already exists." };
        }

        var existingByEmail = await unitOfWork.Users.FindAsync(u => u.Email == request.Email, cancellationToken);
        if (existingByEmail.Count > 0)
        {
            return new AuthResponseDto { Succeeded = false, Message = "Email already exists." };
        }

        var userRole = (await unitOfWork.Roles.FindAsync(
                r => r.RoleName != null
                    && (r.RoleName.Trim().ToUpper() == "USER" || r.RoleName.Trim().ToUpper() == "STUDENT"),
                cancellationToken))
            .FirstOrDefault();

        if (userRole is null)
        {
            userRole = new Role { RoleName = "User" };
            await unitOfWork.Roles.AddAsync(userRole, cancellationToken);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        var user = new User
        {
            Username = request.Username,
            PasswordHash = passwordHasher.Hash(request.Password),
            Email = request.Email,
            RoleId = userRole.RoleId,
            IsActive = false
        };

        await unitOfWork.Users.AddAsync(user, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        var student = new Student
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            DateOfBirth = request.DateOfBirth,
            Address = request.Address,
            ProgramId = request.ProgramId,
            UserId = user.UserId
        };

        await unitOfWork.Students.AddAsync(student, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return new AuthResponseDto
        {
            Succeeded = true,
            Message = "Registration successful. Awaiting Admin approval.",
            UserId = user.UserId,
            Username = user.Username,
            RoleName = "User"
        };
    }
}
