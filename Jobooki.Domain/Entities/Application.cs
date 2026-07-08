using Jobooki.Domain.Common;
using Jobooki.Domain.Enums;

namespace Jobooki.Domain.Entities;

public class Application : BaseEntity
{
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
        
    }
}