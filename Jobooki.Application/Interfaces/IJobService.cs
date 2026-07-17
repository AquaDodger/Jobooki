using Jobooki.Application.DTOs.Job;
using Jobooki.Domain.Enums;

namespace Jobooki.Application.Interfaces;

public interface IJobService
{
    public Task CreateAsync(Guid employerId, CreateJobDto dto);
    public Task UpdateAsync(Guid employerId, UpdateJobDto dto);
    public Task DeleteAsync(Guid employerId, Guid jobId);
    public Task<List<JobDto>> GetMyJobsAsync(Guid employerId);
    public Task<JobDto> GetDetailsAsync(Guid jobId);
    public Task ChangeStatusAsync(Guid employerId, Guid jobId, JobStatus status);
}