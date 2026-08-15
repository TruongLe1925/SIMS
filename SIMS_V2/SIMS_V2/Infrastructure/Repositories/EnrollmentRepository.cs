using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class EnrollmentRepository : GenericRepository<Enrollment>, IEnrollmentRepository
{
    public EnrollmentRepository(SimsDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<Enrollment>> GetByClassIdAsync(int classId, CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking().Where(x => x.ClassId == classId).ToListAsync(cancellationToken);
    }

    public async Task<Enrollment?> GetByStudentClassAsync(int studentId, int classId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.StudentId == studentId && x.ClassId == classId, cancellationToken);
    }
}
