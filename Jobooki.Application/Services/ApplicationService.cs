using Jobooki.Application.Interfaces;
using Jobooki.Domain.Enums;
using Jobooki.Domain.Settings;
using Jobooki.Persistence.DTOs.Application;
using Jobooki.Persistence.Interfaces;
using Microsoft.Extensions.Logging;

namespace Jobooki.Application.Services;

public class ApplicationService(
    IApplicationRepository applicationRepository,
    IJobRepository jobRepository,
    IEmailService emailService,
    ILogger<ApplicationService> logger)
    : IApplicationService
{
    public async Task ApplyAsync(Guid userId, CreateApplicationDto dto)
    {
        var job = await jobRepository.GetByIdAsync(dto.JobId);

        if (job is null)
            throw new Exception("Job not found.");

        var exists = await applicationRepository.ExistsAsync(userId, dto.JobId);

        if (exists)
            throw new Exception("You have already applied for this job.");

        var application = new Domain.Entities.Application
        {
            UserId = userId,
            JobId = dto.JobId,
            ResumeId = dto.ResumeId,
            Status = ApplicationStatus.Pending
        };

        await applicationRepository.AddAsync(application);
        await applicationRepository.SaveChangesAsync();

        var employerEmails = job.Company?.Employers?
            .Select(x => x.Email)
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x!)
            .Distinct()
            .ToList() ?? new List<string>();

        foreach (var email in employerEmails)
        {
            await SendEmailSafelyAsync(
                email,
                "New Job Application",
                $"""
                 <h2>New Application</h2>
                 <p>A new application has been submitted for the job <b>"{job.Title}"</b>.</p>
                 <p>Please review the application in your panel.</p>
                 """);
        }
    }

    private async Task SendEmailSafelyAsync(string email, string subject, string body)
    {
        try
        {
            await emailService.SendAsync(email, subject, body);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send email to {Email}. Subject: {Subject}", email, subject);
        }
    }

    public async Task<List<ApplicationDto>> GetUserApplicationsAsync(Guid userId)
    {
        var applications = await applicationRepository.GetUserApplicationsAsync(userId);

        return applications.Select(x => new ApplicationDto(
            x.Id,
            x.JobId,
            x.UserId,
            x.ResumeId,
            x.Status,
            x.CreatedAt
        )).ToList();
    }
    


    public async Task ChangeStatusAsync(
        Guid employerId,
        Guid applicationId,
        ApplicationStatus status)
    {
        var application = await applicationRepository.GetByIdAsync(applicationId);

        if (application is null)
            throw new Exception("Application not found.");

        if (application.Job.CompanyId != employerId)
            throw new Exception("Access denied.");

        application.Status = status;

        await applicationRepository.UpdateAsync(application);
        await applicationRepository.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(application.User.Email))
        {
            await SendEmailSafelyAsync(
                application.User.Email,
                "Application Status Changed",
                $"""
                 <h2>Hello {application.User.FullName}</h2>
                 <p>Your application for the job <b>"{application.Job.Title}"</b> has been updated to: <b>{status}</b>.</p>
                 """);
        }
    }

    public async Task CancelAsync(Guid userId, Guid applicationId)
    {
        var application = await applicationRepository.GetByIdAsync(applicationId);

        if (application is null)
            throw new Exception("Application not found.");

        if (application.UserId != userId)
            throw new Exception("Access denied.");

        if (application.Status != ApplicationStatus.Pending)
            throw new Exception("Only pending applications can be cancelled.");

        application.Status = ApplicationStatus.Cancelled;

        await applicationRepository.UpdateAsync(application);
        await applicationRepository.SaveChangesAsync();
    }
    
    public async Task<List<ApplicationDto>> GetEmployerApplicationsAsync(Guid employerId)
    {
        var applications = await applicationRepository.GetEmployerApplicationsAsync(employerId);

        var result = new List<ApplicationDto>();

        foreach (var application in applications)
        {
            result.Add(new ApplicationDto(
                application.Id,
                application.JobId,
                application.UserId,
                application.ResumeId,
                application.Status,
                application.CreatedAt));
        }

        return result;
    }
    public async Task<ApplicationDto> GetDetailsAsync(
        Guid userId,
        Guid applicationId)
    {
        var application =
            await applicationRepository.GetUserApplicationByIdAsync(
                applicationId,
                userId);

        if (application is null)
            throw new Exception("Application not found.");

        return new ApplicationDto(
            application.Id,
            application.JobId,
            application.UserId,
            application.ResumeId,
            application.Status,
            application.CreatedAt);
    }

    public async Task<ApplicationDto> GetApplicationByJobIdAndUserIdAsync(
        Guid jobId,
        Guid userId)
    {
        var application =
            await applicationRepository.GetApplicationByJobIdAndUserIdAsync(
                jobId,
                userId);

        if (application is null)
            throw new Exception("Application not found.");

        return new ApplicationDto(
            application.Id,
            application.JobId,
            application.UserId,
            application.ResumeId,
            application.Status,
            application.CreatedAt);
    }
}