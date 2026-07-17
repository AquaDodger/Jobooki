using Jobooki.Domain.Entities;

namespace Jobooki.Persistence.Interfaces;

public interface IJobRepository
{
    Task<List<Job>> GetEmployerJobsAsync(Guid employerId);

    Task<Job?> GetByIdAsync(Guid id);

    Task AddAsync(Job job);

    Task UpdateAsync(Job job);

    Task DeleteAsync(Guid id);

    Task SaveChangesAsync();
}