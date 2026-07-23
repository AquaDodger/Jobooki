using Jobooki.Domain.Enums;

namespace Jobooki.Persistence.DTOs.Job;

public class JobSearchDto
{
    public string? Title { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? CityId { get; set; }
    public EmploymentType? EmploymentType { get; set; }
    public decimal? MinSalary { get; set; }
    public decimal? MaxSalary { get; set; }
}