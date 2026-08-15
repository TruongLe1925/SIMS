using SIMS_V2.Domain.Entities;

namespace SIMS_V2.Application.Interfaces.Repositories;

public interface IEnrollmentRepository : IGenericRepository<Enrollment>
{
    Task<IReadOnlyList<Enrollment>> GetByClassIdAsync(int classId, CancellationToken cancellationToken = default);
    Task<Enrollment?> GetByStudentClassAsync(int studentId, int classId, CancellationToken cancellationToken = default);
}
