namespace Jobooki.Persistence.DTOs.Job;

public class EmployerListDto
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public bool IsApproved { get; set; }
}