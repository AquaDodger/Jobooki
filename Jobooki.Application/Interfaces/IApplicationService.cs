
using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Application;

namespace Jobooki.Application.Interfaces;

public interface IApplicationService
{
    public Task ApplyAsync(Guid applicantId, CreateApplicationDto dto);
    public Task<List<ApplicationDto>> GetUserApplicationsAsync(Guid applicantId);
    public Task ChangeStatusAsync(Guid employerId, Guid applicationId, ApplicationStatus status);
    public Task CancelAsync(Guid applicantId, Guid applicationId);
    public Task<List<ApplicationDto>> GetEmployerApplicationsAsync(Guid employerId);
    public Task<ApplicationDto> GetDetailsAsync(Guid userId, Guid applicationId);
    public Task<ApplicationDto> GetApplicationByJobIdAndUserIdAsync(Guid jobId, Guid userId);
}