using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.Interfaces;

public interface IJobRepository
{
    Task<List<Job>> GetEmployerJobsAsync(Guid employerId);

    Task<Job?> GetByIdAsync(Guid id);

    Task AddAsync(Job job);

    Task UpdateAsync(Job job);

    Task DeleteAsync(Guid id);

    Task SaveChangesAsync();
    Task<List<Job>> GetAllActiveJobsAsync();
    Task<List<Job>> SearchAsync(
        string? title,
        EmploymentType? employmentType,
        Guid? categoryId,
        decimal? minSalary,
        decimal? maxSalary,
        int page,
        int pageSize);
    IQueryable<Job> Search();
    
    Task<List<Job>> GetAllIncludingDeletedAsync();

    Task<Job?> GetByIdIncludingDeletedAsync(Guid id);
}