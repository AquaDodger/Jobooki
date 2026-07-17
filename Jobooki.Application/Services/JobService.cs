using Jobooki.Application.DTOs.Job;
using Jobooki.Application.Interfaces;
using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
using Jobooki.Persistence.Interfaces;

namespace Jobooki.Application.Services;

public class JobService : IJobService
{
    private readonly IJobRepository _jobRepository;

    public JobService(IJobRepository jobRepository)
    {
        _jobRepository = jobRepository;
    }

    public async Task CreateAsync(Guid companyId, CreateJobDto dto)
    {
        var job = new Job(
            dto.Title,
            dto.Description,
            dto.Salary,
            dto.Deadline);

        job.CompanyId = companyId;
        job.CategoryId = dto.CategoryId;
        job.CompanyBranchId = dto.CompanyBranchId;
        job.EmploymentType = dto.EmploymentType;
        job.Status = JobStatus.Active;

        await _jobRepository.AddAsync(job);
        await _jobRepository.SaveChangesAsync();
    }

    public async Task UpdateAsync(Guid companyId, UpdateJobDto dto)
    {
        var job = await _jobRepository.GetByIdAsync(dto.Id);

        if (job is null)
            throw new Exception("Job not found.");

        if (job.CompanyId != companyId)
            throw new Exception("Access denied.");

        job.Title = dto.Title;
        job.Description = dto.Description;
        job.Salary = dto.Salary;
        job.EmploymentType = dto.EmploymentType;
        job.CategoryId = dto.CategoryId;
        job.CompanyBranchId = dto.CompanyBranchId;

        await _jobRepository.UpdateAsync(job);
        await _jobRepository.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid companyId, Guid jobId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        if (job.CompanyId != companyId)
            throw new Exception("Access denied.");

        await _jobRepository.DeleteAsync(jobId);
        await _jobRepository.SaveChangesAsync();
    }

    public async Task<List<JobDto>> GetMyJobsAsync(Guid employerId)
    {
        var jobs = await _jobRepository.GetEmployerJobsAsync(employerId);

        return jobs.Select(x => new JobDto(
            x.Id,
            x.Title,
            x.Description,
            x.Salary,
            x.Deadline,
            x.EmploymentType,
            x.Status)).ToList();
    }

    public async Task<JobDto> GetDetailsAsync(Guid jobId)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        return new JobDto(
            job.Id,
            job.Title,
            job.Description,
            job.Salary,
            job.Deadline,
            job.EmploymentType,
            job.Status);
    }

    public async Task ChangeStatusAsync(
        Guid companyId,
        Guid jobId,
        JobStatus status)
    {
        var job = await _jobRepository.GetByIdAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        if (job.CompanyId != companyId)
            throw new Exception("Access denied.");

        job.Status = status;

        await _jobRepository.UpdateAsync(job);
        await _jobRepository.SaveChangesAsync();
    }
}