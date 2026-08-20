using Jobooki.Domain.Enums;
using Jobooki.Persistence.DTOs.Job;

namespace Jobooki.Presentation.Models;

public class ApplicationItemViewModel
{
    public Guid Id { get; set; }
    public Guid JobId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantPhone { get; set; } = string.Empty;
    public string ResumeTitle { get; set; } = string.Empty;
    public string ResumeSummary { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public DateTime AppliedAt { get; set; }
}

public class EmployerDashboardViewModel
{
    public int TotalJobs { get; set; }
    public int ActiveJobs { get; set; }
    public int PendingApplications { get; set; }
    public List<JobDto> RecentJobs { get; set; } = [];
    public bool IsApproved { get; set; }
}
