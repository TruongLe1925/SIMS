using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class StudentRepository(SimsDbContext dbContext) : GenericRepository<Student>(dbContext), IStudentRepository
{
    public async Task<Student?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Students
            .Include(s => s.Program)
            .FirstOrDefaultAsync(s => s.UserId == userId, cancellationToken);
    }

    public async Task<IReadOnlyList<Student>> GetByProgramIdAsync(int programId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Students
            .AsNoTracking()
            .Where(s => s.ProgramId == programId)
            .ToListAsync(cancellationToken);
    }
}
