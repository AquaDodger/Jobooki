namespace Jobooki.Persistence.DTOs.Job;

public class JobSeekerDetailsDto
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public DateOnly BirthDate { get; set; }
}