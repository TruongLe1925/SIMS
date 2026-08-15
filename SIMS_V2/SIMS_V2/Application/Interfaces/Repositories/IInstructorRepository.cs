using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Repositories;

public interface IInstructorRepository : IGenericRepository<Instructor>
{
    Task<Instructor?> GetByUserIdAsync(int userId, CancellationToken cancellationToken = default);
}
