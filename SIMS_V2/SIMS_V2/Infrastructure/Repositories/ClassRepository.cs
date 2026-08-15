using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class ClassRepository : GenericRepository<CourseClass>, IClassRepository
{
    public ClassRepository(SimsDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<CourseClass>> GetByInstructorIdAsync(int instructorId, CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking().Where(x => x.InstructorId == instructorId).ToListAsync(cancellationToken);
    }
}
