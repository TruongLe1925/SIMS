using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class InstructorRepository : GenericRepository<Instructor>, IInstructorRepository
{
    public InstructorRepository(SimsDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<Instructor?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking().FirstOrDefaultAsync(x => x.UserId == userId, cancellationToken);
    }
}
