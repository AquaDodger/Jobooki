using Jobooki.Domain.Entities;

namespace Jobooki.Persistence.Interfaces;

public interface IJobSeekerRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task UpdateAsync(User user);
    Task SaveChangesAsync();
}