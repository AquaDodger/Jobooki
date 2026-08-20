using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Application : BaseEntity
{
    public Application()
    {
        
    }
    public Guid UserId { get; set; }
    public Guid JobId { get; set; }
    public Guid ResumeId { get; set; }

    public User User { get; set; }
    public Job Job { get; set; }
    public Resume Resume { get; set; }

    public ApplicationStatus Status { get; set; }

    public string? Description { get; set; }
    public override void Validate()
    {
        if (UserId == Guid.Empty)
            throw new ArgumentException("UserId is required.");

        if (JobId == Guid.Empty)
            throw new ArgumentException("JobId is required.");

        if (ResumeId == Guid.Empty)
            throw new ArgumentException("ResumeId is required.");

        if (!string.IsNullOrWhiteSpace(Description) && Description.Length > 1000)
            throw new ArgumentException("Description cannot exceed 1000 characters.");
    }
}