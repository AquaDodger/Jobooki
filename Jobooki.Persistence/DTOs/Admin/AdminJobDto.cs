namespace Jobooki.Persistence.DTOs.Admin;

public class AdminJobDto
{
    public Guid JobId { get; set; }

    public string Title { get; set; } = null!;

    public string CompanyName { get; set; } = null!;

    public bool IsDeleted { get; set; }

    public bool IsFeatured { get; set; }
}