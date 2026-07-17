
using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Application;

namespace Jobooki.Application.Interfaces;

public interface IApplicationService
{
    public Task ApplyAsync(Guid applicantId, CreateApplicationDto dto);
    public Task<List<ApplicationDto>> GetMyApplicationsAsync(Guid applicantId);
    public Task<List<ApplicationDto>> GetCompanyApplicationsAsync(Guid employerId);
    public Task ChangeStatusAsync(Guid employerId, Guid applicationId, ApplicationStatus status);
    public Task DeleteAsync(Guid applicantId, Guid applicationId);
}