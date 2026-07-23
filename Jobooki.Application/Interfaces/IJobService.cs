using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Job;

namespace Jobooki.Application.Interfaces;

public interface IJobService
{
    public Task CreateAsync(Guid employerId, CreateJobDto dto);
    public Task UpdateAsync(Guid employerId, UpdateJobDto dto);
    public Task DeleteAsync(Guid employerId, Guid jobId);
    public Task<List<JobDto>> GetEmployerJobs(Guid employerId);
    public Task<JobDto> GetJobDetailsAsync(Guid jobId);
    public Task ChangeStatusAsync(Guid employerId, Guid jobId, JobStatus status);
    public Task<List<JobListDto>> SearchAsync(JobSearchDto dto);
    public Task<List<JobListDto>> GetActiveJobsAsync();
}