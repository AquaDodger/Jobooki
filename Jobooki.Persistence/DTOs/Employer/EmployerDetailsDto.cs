namespace Jobooki.Persistence.DTOs.Job;

public class EmployerDetailsDto
{
    public Guid UserId { get; set; }

    public string FullName { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public bool IsApproved { get; set; }

    public string CompanyName { get; set; } = null!;

    public string CompanyDescription { get; set; } = null!;

    public string? Website { get; set; }

    public string CompanyPhoneNumber { get; set; } = null!;
}