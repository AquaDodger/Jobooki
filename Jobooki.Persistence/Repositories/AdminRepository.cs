using Jobooki.Domain.Constants;
using Jobooki.Domain.Entities;
using Jobooki.Domain.Enums;
using Jobooki.Persistence.Context;
using Jobooki.Persistence.DTOs.Admin;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.Interfaces;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Jobooki.Persistence.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly JobookiDbContext _context;
    private readonly UserManager<User> _userManager;

    public AdminRepository(
        JobookiDbContext context,
        UserManager<User> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    #region Dashboard

    public async Task<DashboardDto> GetDashboardAsync()
    {
        var employerIds =
            await _userManager.GetUsersInRoleAsync(AppRoles.Employer);

        var jobSeekerIds =
            await _userManager.GetUsersInRoleAsync(AppRoles.JobSeeker);

        return new DashboardDto
        {
            EmployersCount = employerIds.Count,

            PendingEmployersCount =
                employerIds.Count(x => !x.IsApproved),

            JobSeekersCount = jobSeekerIds.Count,

            ActiveJobsCount =
                await _context.Jobs.CountAsync(x =>
                    !x.IsDeleted &&
                    x.Status == JobStatus.Active),

            InactiveJobsCount =
                await _context.Jobs.CountAsync(x =>
                    !x.IsDeleted &&
                    x.Status != JobStatus.Active),

            ApplicationsCount =
                await _context.Applications.CountAsync(x =>
                    !x.IsDeleted)
        };
    }

    #endregion

    #region Employers

    public async Task<List<EmployerListDto>> GetEmployersAsync()
    {
        /*var employers =
            await _userManager.GetUsersInRoleAsync(AppRoles.Employer);

        return employers.Select(x => new EmployerListDto
        {
            UserId = x.Id,
            FullName = x.FullName,
            Email = x.Email!,
            CompanyName = x.Company!.Name,
            IsApproved = x.IsApproved
        }).ToList();*/
        return await _context.Users
            .Include(x => x.Company)
            .Where(x => !x.IsDeleted)
            .Where(x => x.Company != null)
            .Select(x => new EmployerListDto
            {
                UserId = x.Id,
                FullName = x.FullName,
                Email = x.Email!,
                CompanyName = x.Company!.Name,
                IsApproved = x.IsApproved
            })
            .ToListAsync();
    }

    public async Task<EmployerDetailsDto?> GetEmployerAsync(Guid employerId)
    {
        return await _context.Users
            .Include(x => x.Company)
            .Where(x => x.Id == employerId)
            .Select(x => new EmployerDetailsDto
            {
                UserId = x.Id,
                FullName = x.FullName,
                Email = x.Email!,
                PhoneNumber = x.PhoneNumber!,
                IsApproved = x.IsApproved,

                CompanyName = x.Company!.Name,
                CompanyDescription = x.Company.Description,
                CompanyPhoneNumber = x.Company.PhoneNumber,
                Website = x.Company.Website
            })
            .FirstOrDefaultAsync();
    }

    public async Task ApproveEmployerAsync(Guid employerId)
    {
        var employer = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == employerId);

        if (employer == null)
            throw new Exception("Employer not found.");

        employer.IsApproved = true;
        employer.ModifiedAt = DateTime.UtcNow;
    }

    public async Task RejectEmployerAsync(Guid employerId)
    {
        var employer = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == employerId);

        if (employer == null)
            throw new Exception("Employer not found.");

        employer.IsDeleted = true;
        employer.DeletedAt = DateTime.UtcNow;
        employer.ModifiedAt = DateTime.UtcNow;
    }
 public async Task<List<JobSeekerListDto>> GetJobSeekersAsync()
    {
        var users =
            await _userManager.GetUsersInRoleAsync(AppRoles.JobSeeker);

        return users.Select(x => new JobSeekerListDto
        {
            UserId = x.Id,
            FullName = x.FullName,
            Email = x.Email!,
            IsDeleted = x.IsDeleted
        }).ToList();
    }

    public async Task<JobSeekerDetailsDto?> GetJobSeekerAsync(Guid userId)
    {
        return await _context.Users
            .Where(x => x.Id == userId)
            .Select(x => new JobSeekerDetailsDto
            {
                UserId = x.Id,
                FullName = x.FullName,
                Email = x.Email!,
                PhoneNumber = x.PhoneNumber!,
                BirthDate = x.BirthDate
            })
            .FirstOrDefaultAsync();
    }

    public async Task ActivateJobSeekerAsync(Guid userId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user is null)
            throw new Exception("User not found.");

        user.IsDeleted = false;
        user.DeletedAt = null;
        user.ModifiedAt = DateTime.UtcNow;
    }

    public async Task DeactivateJobSeekerAsync(Guid userId)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(x => x.Id == userId);

        if (user is null)
            throw new Exception("User not found.");

        user.IsDeleted = true;
        user.DeletedAt = DateTime.UtcNow;
        user.ModifiedAt = DateTime.UtcNow;
    }

    #endregion

    #region Jobs

    public async Task<List<AdminJobDto>> GetJobsAsync()
    {
        return await _context.Jobs
            .Include(x => x.Company)
            .Select(x => new AdminJobDto
            {
                JobId = x.Id,
                Title = x.Title,
                CompanyName = x.Company.Name,
                IsDeleted = x.IsDeleted,
                IsFeatured = x.IsFeatured
            })
            .ToListAsync();
    }

    public async Task<Job?> GetJobAsync(Guid jobId)
    {
        return await _context.Jobs
            .Include(x => x.Company)
            .Include(x => x.CompanyBranch)
            .Include(x => x.Category)
            .FirstOrDefaultAsync(x => x.Id == jobId);
    }

    public async Task ActivateJobAsync(Guid jobId)
    {
        var job = await GetJobAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        job.Status = JobStatus.Active;
        job.ModifiedAt = DateTime.UtcNow;
    }

    public async Task DeactivateJobAsync(Guid jobId)
    {
        var job = await GetJobAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        job.Status = JobStatus.Closed;
        job.ModifiedAt = DateTime.UtcNow;
    }
    

    public async Task FeatureJobAsync(Guid jobId, DateTime? featuredUntil = null)
    {
        var job = await GetJobAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        if (featuredUntil.HasValue && featuredUntil <= DateTime.UtcNow)
            throw new Exception("FeaturedUntil must be in the future.");

        job.IsFeatured = true;
        job.FeaturedUntil = featuredUntil ?? DateTime.UtcNow.AddDays(30);
        job.ModifiedAt = DateTime.UtcNow;
    }

    public async Task UnFeatureJobAsync(Guid jobId)
    {
        var job = await GetJobAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        job.IsFeatured = false;
        job.FeaturedUntil = null;
        job.ModifiedAt = DateTime.UtcNow;
    }

    public async Task DeleteJobAsync(Guid jobId)
    {
        var job = await GetJobAsync(jobId);

        if (job is null)
            throw new Exception("Job not found.");

        job.SetAsDeleted();
    }

    #endregion

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
