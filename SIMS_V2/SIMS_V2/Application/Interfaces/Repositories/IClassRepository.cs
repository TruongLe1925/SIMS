using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Repositories;

public interface IClassRepository : IGenericRepository<CourseClass>
{
    Task<IReadOnlyList<CourseClass>> GetByInstructorIdAsync(int instructorId, CancellationToken cancellationToken = default);
}
