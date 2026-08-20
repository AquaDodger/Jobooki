using Jobooki.Application.Interfaces;
using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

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

    public async Task<List<JobDto>> GetEmployerJobs(Guid employerId)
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

    public async Task<JobDto> GetJobDetailsAsync(Guid jobId)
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
    
    public async Task<List<JobListDto>> GetActiveJobsAsync()
    {
        var jobs = await _jobRepository.GetAllActiveJobsAsync();

        return jobs.Select(x => new JobListDto(
            x.Id,
            x.Title,
            x.Salary,
            x.EmploymentType,
            x.Company?.Name ?? "نامشخص",
            x.CompanyBranch?.City?.Name ?? "محل کار مشخص نشده",
            x.CompanyBranch?.Name,
            x.CompanyBranch?.Address,
            x.Deadline
        )).ToList();
    }
    
    public async Task<List<JobListDto>> SearchAsync(JobSearchDto dto)
    {
        var query = _jobRepository.Search();

        if (!string.IsNullOrWhiteSpace(dto.Title))
            query = query.Where(x =>
                x.Title.Contains(dto.Title));

        if (dto.CategoryId.HasValue)
            query = query.Where(x =>
                x.CategoryId == dto.CategoryId);

        if (dto.CityId.HasValue)
            query = query.Where(x =>
                x.CompanyBranch != null && x.CompanyBranch.CityId == dto.CityId);

        if (dto.EmploymentType.HasValue)
            query = query.Where(x =>
                x.EmploymentType == dto.EmploymentType);

        if (dto.MinSalary.HasValue)
            query = query.Where(x =>
                x.Salary >= dto.MinSalary);

        if (dto.MaxSalary.HasValue)
            query = query.Where(x =>
                x.Salary <= dto.MaxSalary);

        return await query
            .Select(x => new JobListDto(
                x.Id,
                x.Title,
                x.Salary,
                x.EmploymentType,
                x.Company != null ? x.Company.Name : "نامشخص",
                x.CompanyBranch != null && x.CompanyBranch.City != null
                    ? x.CompanyBranch.City.Name
                    : "محل کار مشخص نشده",
                x.CompanyBranch != null ? x.CompanyBranch.Name : null,
                x.CompanyBranch != null ? x.CompanyBranch.Address : null,
                x.Deadline))
            .ToListAsync();
    }
}