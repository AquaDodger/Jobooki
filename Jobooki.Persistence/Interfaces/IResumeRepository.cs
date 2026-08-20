using Jobooki.Domain.Entities;

namespace Jobooki.Persistence.Interfaces;

public interface IResumeRepository
{
    Task<Resume?> GetByUserIdAsync(Guid userId);
    Task AddAsync(Resume resume);
    Task UpdateAsync(Resume resume);
    Task DeleteAsync(Guid id);
    Task SaveChangesAsync();
}