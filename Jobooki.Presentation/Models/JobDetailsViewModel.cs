using Jobooki.Domain.Enums;

namespace Jobooki.Presentation.Models;

public class JobDetailsViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime Deadline { get; set; }
    public EmploymentType EmploymentType { get; set; }
    public JobStatus Status { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string CategoryName { get; set; } = string.Empty;
    public string CityName { get; set; } = string.Empty;
    public string BranchAddress { get; set; } = string.Empty;
    public bool IsFeatured { get; set; }
    public bool CanApply { get; set; }
    public bool HasApplied { get; set; }
}
