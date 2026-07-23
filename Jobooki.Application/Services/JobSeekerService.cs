using Jobooki.Application.Interfaces;
using Jobooki.Domain.Entities;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.DTOs.Resume;
using Jobooki.Persistence.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Jobooki.Application.Services;

public class JobSeekerService : IJobSeekerService
{
    private readonly UserManager<User> _userManager;
    private readonly IResumeRepository _resumeRepository;

    public JobSeekerService(UserManager<User> userManager, IResumeRepository resumeRepository)
    {
        _userManager = userManager;
        _resumeRepository = resumeRepository;
    }

    public async Task<JobSeekerProfileDto> GetProfileAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            throw new Exception("User not found.");

        return new JobSeekerProfileDto(
            user.Id,
            user.FirstName,
            user.LastName,
            user.Email!,
            user.PhoneNumber!,
            user.BirthDate,
            user.ProvinceId,
            user.CityId);
    }

    public async Task UpdateProfileAsync(Guid userId, UpdateJobSeekerProfileDto dto)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());

        if (user is null)
            throw new Exception("User not found.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;
        user.ProvinceId = dto.ProvinceId;
        user.CityId = dto.CityId;
        user.ModifiedAt = DateTime.UtcNow;

        var result = await _userManager.UpdateAsync(user);

        if (!result.Succeeded)
            throw new Exception(result.Errors.First().Description);
    }
    
    public async Task UploadResumeAsync(Guid userId, UploadResumeDto dto)
    {
        var resume = await _resumeRepository.GetByUserIdAsync(userId);

        if (resume == null)
        {
            resume = new Resume(
                dto.Title,
                dto.Summary,
                userId);

            await _resumeRepository.AddAsync(resume);
        }
        else
        {
            resume.Title = dto.Title;
            resume.Summary = dto.Summary;

            await _resumeRepository.UpdateAsync(resume);
        }

        await _resumeRepository.SaveChangesAsync();
    }
    
    public async Task DeleteResumeAsync(Guid userId)
    {
        var resume = await _resumeRepository.GetByUserIdAsync(userId);

        if (resume == null)
            throw new Exception("Resume not found.");

        await _resumeRepository.DeleteAsync(resume.Id);

        await _resumeRepository.SaveChangesAsync();
    }

    public async Task<Resume?> GetResumeAsync(Guid userId)
    {
        var resume = await _resumeRepository.GetByUserIdAsync(userId);

        if (resume is null)
            throw new Exception("Resume not found.");

        return resume;
    }
}