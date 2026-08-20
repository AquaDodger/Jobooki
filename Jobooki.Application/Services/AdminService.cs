using Jobooki.Application.Interfaces;
using Jobooki.Domain.Entities;
using Jobooki.Domain.Settings;
using Jobooki.Persistence.DTOs.Admin;
using Jobooki.Persistence.DTOs.Job;
using Jobooki.Persistence.Interfaces;
using Microsoft.Extensions.Logging;

namespace Jobooki.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly IEmailService _emailService;
    private readonly ILogger<AdminService> _logger;

    public AdminService(
        IAdminRepository adminRepository,
        IEmailService emailService,
        ILogger<AdminService> logger)
    {
        _adminRepository = adminRepository;
        _emailService = emailService;
        _logger = logger;
    }
    

    public Task<DashboardDto> GetDashboardAsync()
        => _adminRepository.GetDashboardAsync();

    public Task<List<EmployerListDto>> GetEmployersAsync()
        => _adminRepository.GetEmployersAsync();

    public Task<EmployerDetailsDto?> GetEmployerAsync(Guid employerId)
        => _adminRepository.GetEmployerAsync(employerId);

    public async Task ApproveEmployerAsync(Guid employerId)
    {
        var employer = await _adminRepository.GetEmployerAsync(employerId);

        if (employer == null)
            throw new Exception("Employer not found.");

        await _adminRepository.ApproveEmployerAsync(employerId);
        await _adminRepository.SaveChangesAsync();

        await SendEmailSafelyAsync(
            employer.Email,
            "Employer Account Approved",
            $"""
             <h2>Hello {employer.FullName}</h2>
             <p>Your employer account has been approved.</p>
             <p>You can now log in and publish jobs.</p>
             """);
    }

    private async Task SendEmailSafelyAsync(string email, string subject, string body)
    {
        try
        {
            await _emailService.SendAsync(email, subject, body);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send email to {Email}. Subject: {Subject}", email, subject);
        }
    }

    public async Task RejectEmployerAsync(Guid employerId)
    {
        var employer = await _adminRepository.GetEmployerAsync(employerId);

        if (employer == null)
            throw new Exception("Employer not found.");

        await _adminRepository.RejectEmployerAsync(employerId);
        await _adminRepository.SaveChangesAsync();

        await SendEmailSafelyAsync(
            employer.Email,
            "Employer Account Rejected",
            $"""
             <h2>Hello {employer.FullName}</h2>
             <p>Unfortunately your employer account request has been rejected.</p>
             """);
    }

    public Task<List<JobSeekerListDto>> GetJobSeekersAsync()
        => _adminRepository.GetJobSeekersAsync();

    public Task<JobSeekerDetailsDto?> GetJobSeekerAsync(Guid userId)
        => _adminRepository.GetJobSeekerAsync(userId);

    public async Task ActivateJobSeekerAsync(Guid userId)
    {
        await _adminRepository.ActivateJobSeekerAsync(userId);
        await _adminRepository.SaveChangesAsync();
    }

    public async Task DeactivateJobSeekerAsync(Guid userId)
    {
        await _adminRepository.DeactivateJobSeekerAsync(userId);
        await _adminRepository.SaveChangesAsync();
    }

    public Task<List<AdminJobDto>> GetJobsAsync()
        => _adminRepository.GetJobsAsync();

    public Task<Job?> GetJobAsync(Guid jobId)
        => _adminRepository.GetJobAsync(jobId);

    public async Task ActivateJobAsync(Guid jobId)
    {
        await _adminRepository.ActivateJobAsync(jobId);
        await _adminRepository.SaveChangesAsync();
    }

    public async Task DeactivateJobAsync(Guid jobId)
    {
        await _adminRepository.DeactivateJobAsync(jobId);
        await _adminRepository.SaveChangesAsync();
    }

    public async Task FeatureJobAsync(Guid jobId, DateTime? featuredUntil = null)
    {
        await _adminRepository.FeatureJobAsync(jobId, featuredUntil);
        await _adminRepository.SaveChangesAsync();
    }

    public async Task UnFeatureJobAsync(Guid jobId)
    {
        await _adminRepository.UnFeatureJobAsync(jobId);
        await _adminRepository.SaveChangesAsync();
    }

    public async Task DeleteJobAsync(Guid jobId)
    {
        await _adminRepository.DeleteJobAsync(jobId);
        await _adminRepository.SaveChangesAsync();
    }
    
}