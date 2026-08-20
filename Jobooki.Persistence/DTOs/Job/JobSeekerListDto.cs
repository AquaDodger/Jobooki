namespace Jobooki.Persistence.DTOs.Job;

public class JobSeekerListDto
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public bool IsDeleted { get; set; }
}