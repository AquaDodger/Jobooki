using Jobooki.Domain.Enums;

namespace Jobooki.Presentation.Models;

public class ViewCandidateViewModel
{
    public Guid ApplicationId { get; set; }
    public string JobTitle { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ApplicantName { get; set; } = string.Empty;
    public string ApplicantPhone { get; set; } = string.Empty;
    public string ApplicantProvince { get; set; } = string.Empty;
    public string ApplicantCity { get; set; } = string.Empty;
    public string ResumeTitle { get; set; } = string.Empty;
    public string ResumeSummary { get; set; } = string.Empty;
    public string ResumeFileName { get; set; } = string.Empty;
    public DateTime AppliedAt { get; set; }
    public ApplicationStatus Status { get; set; }
}