using Microsoft.EntityFrameworkCore;
using SIMS_V2.Application.Interfaces.Repositories;
using SIMS_V2.Domain.Entities;
using SIMS_V2.Infrastructure.Data;

namespace SIMS_V2.Infrastructure.Repositories;

public class StudentCourseRepository : GenericRepository<StudentCourse>, IStudentCourseRepository
{
    public StudentCourseRepository(SimsDbContext dbContext) : base(dbContext)
    {
    }

    public async Task<IReadOnlyList<StudentCourse>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking()
            .Include(x => x.Course)
            .Where(x => x.StudentId == studentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<StudentCourse?> GetByStudentCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(x => x.StudentId == studentId && x.CourseId == courseId, cancellationToken);
    }
}
