using Jobooki.Domain.Entities;
using Jobooki.Persistence.DTOs.Admin;
using Jobooki.Persistence.DTOs.Job;

namespace Jobooki.Persistence.Interfaces;

public interface IAdminRepository
{
    // Employer
    public Task<List<EmployerListDto>> GetEmployersAsync();

    public Task<EmployerDetailsDto?> GetEmployerAsync(Guid employerId);

    public Task ApproveEmployerAsync(Guid employerId);

    public Task RejectEmployerAsync(Guid employerId);

    // JobSeeker
    public Task<List<JobSeekerListDto>> GetJobSeekersAsync();

    public Task<JobSeekerDetailsDto?> GetJobSeekerAsync(Guid userId);

    public Task ActivateJobSeekerAsync(Guid userId);

    public Task DeactivateJobSeekerAsync(Guid userId);

    // Jobs
    public Task<List<AdminJobDto>> GetJobsAsync();

    public Task<Job?> GetJobAsync(Guid jobId);

    public Task ActivateJobAsync(Guid jobId);

    public Task DeactivateJobAsync(Guid jobId);

    public Task FeatureJobAsync(Guid jobId, DateTime? featuredUntil = null);

    public Task UnFeatureJobAsync(Guid jobId);

    public Task DeleteJobAsync(Guid jobId);

    // Dashboard
    public Task<DashboardDto> GetDashboardAsync();

    public Task SaveChangesAsync();
}