using Jobooki.Domain.Entities;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.DTOs.Resume;

namespace Jobooki.Application.Interfaces;

public interface IJobSeekerService
{
    Task<JobSeekerProfileDto> GetProfileAsync(Guid userId);
    Task UpdateProfileAsync(Guid userId, UpdateJobSeekerProfileDto dto);
    Task UploadResumeAsync(Guid userId, UploadResumeDto dto);
    Task DeleteResumeAsync(Guid userId);
    Task<Resume?> GetResumeAsync(Guid userId);
}