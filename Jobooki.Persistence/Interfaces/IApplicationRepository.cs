using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Application;

namespace Jobooki.Persistence.Interfaces;

public interface IApplicationRepository
{
    Task<List<Domain.Entities.Application>> GetEmployerApplicationsAsync(Guid employerId);

    Task<List<Domain.Entities.Application>> GetUserApplicationsAsync(Guid userId);

    Task<Domain.Entities.Application?> GetByIdAsync(Guid id);

    Task<bool> ExistsAsync(Guid userId, Guid jobId);

    Task AddAsync(Domain.Entities.Application application);

    Task UpdateAsync(Domain.Entities.Application application);

    Task DeleteAsync( Guid applicationId);

    Task SaveChangesAsync();
    Task<Domain.Entities.Application?> GetUserApplicationByIdAsync(Guid applicationId, Guid userId);

    Task<Domain.Entities.Application?> GetApplicationByJobIdAndUserIdAsync(Guid jobId, Guid userId);
}