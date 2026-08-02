using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class CourseRepository(SimsDbContext dbContext) : GenericRepository<Course>(dbContext), ICourseRepository
{
    public async Task<IReadOnlyList<Course>> GetByProgramIdAsync(int programId, CancellationToken cancellationToken = default)
    {
        return await DbContext.Courses
            .AsNoTracking()
            .Where(c => c.ProgramId == programId)
            .ToListAsync(cancellationToken);
    }
}
